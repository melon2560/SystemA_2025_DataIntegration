using Microsoft.Data.SqlClient;
using Renci.SshNet;
using System.Text;
using System.Configuration;
using System.IO;
using System.Linq;

namespace Batch.Common
{
    internal class ReceiveStoreMaster
    {
        private readonly DBUtil _db = new DBUtil();

        public void Execute()
        {
            try
            {
                DownloadMasterFiles();

                foreach (var file in Directory.GetFiles(_db.RcvDir))
                {
                    if (Path.GetExtension(file) == ".archive") continue;

                    ProcessBinaryFile(file);

                    string archiveDir = Path.Combine(_db.RcvDir, "archive");
                    if (!Directory.Exists(archiveDir)) Directory.CreateDirectory(archiveDir);
                    File.Move(file, Path.Combine(archiveDir, Path.GetFileName(file)), true);
                }
            }
            catch (Exception ex)
            {
                _db.WriteLog(2, "N/A", 2, ex.Message);
                throw;
            }
        }

        private void DownloadMasterFiles()
        {
            var keyFile = new PrivateKeyFile(_db.SftpKeyPath);
            using (var sftp = new SftpClient(_db.SftpServer, _db.SftpUser, keyFile))
            {
                sftp.Connect();
                string remoteDir = "/D:/SystemA/snd";
                var files = sftp.ListDirectory(remoteDir);

                foreach (var file in files)
                {
                    if (file.IsDirectory || !file.Name.StartsWith("ProductMaster")) continue;

                    using (var fs = File.Create(Path.Combine(_db.RcvDir, file.Name)))
                    {
                        sftp.DownloadFile(file.FullName, fs);
                    }
                }
                sftp.Disconnect();
            }
        }

        private void ProcessBinaryFile(string filePath)
        {
            using (var fs = new FileStream(filePath, FileMode.Open))
            using (var reader = new BinaryReader(fs))
            {
                while (fs.Position < fs.Length)
                {
                    byte[] record = reader.ReadBytes(20);
                    if (record.Length < 20) break;

                    string itemCode = ParseBcd(record, 6, 4);
                    int price = ParseBin(record, 10, 4);
                    int cost = ParseBin(record, 14, 4);
                    byte flag = record[18];

                    UpsertProductMaster(itemCode, price, cost, flag);
                }
            }
            _db.WriteLog(2, Path.GetFileName(filePath), 1, "受信・登録成功");
        }

        private void UpsertProductMaster(string itemCode, int price, int cost, byte flag)
        {
            using (var conn = new SqlConnection(_db.ConnectionString))
            {
                conn.Open();
                string sql = $@"
                    IF EXISTS (SELECT 1 FROM {_db.Schema}.product_master WHERE item_code = @code)
                        UPDATE {_db.Schema}.product_master SET price=@p, cost=@c, sale_flag=@f WHERE item_code=@code
                    ELSE
                        INSERT INTO {_db.Schema}.product_master (item_code, price, cost, sale_flag, reg_at) 
                        VALUES (@code, @p, @c, @f, GETDATE())";

                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@code", itemCode);
                    cmd.Parameters.AddWithValue("@p", price);
                    cmd.Parameters.AddWithValue("@c", cost);
                    cmd.Parameters.AddWithValue("@f", flag);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private int ParseBin(byte[] data, int start, int len)
        {
            var target = data.Skip(start).Take(len).Reverse().ToArray();
            return len == 2 ? BitConverter.ToUInt16(target, 0) : BitConverter.ToInt32(target, 0);
        }

        private string ParseBcd(byte[] data, int start, int len)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < len; i++)
            {
                sb.Append((data[start + i] >> 4).ToString("X"));
                sb.Append((data[start + i] & 0x0F).ToString("X"));
            }
            return sb.ToString();
        }
    }
}