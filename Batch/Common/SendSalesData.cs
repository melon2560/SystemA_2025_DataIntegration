using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Renci.SshNet;
using System.Configuration;

namespace Batch.Common
{
    internal class SendSalesData
    {
        private readonly DBUtil _db = new DBUtil();
        private string StoreCode => _db.StoreCode;

        public void Execute(string fromYm, string toYm)
        {
            // DBから集計データを取得
            var sales = GetAggregatedSales(fromYm, toYm);

            // 月ごとにバイナリファイルを作成
            foreach (var monthSales in sales.GroupBy(s => s.AggDate))
            {
                // ファイル作成メソッドを呼び出し、戻り値として作成したパスを受け取る
                string filePath = CreateBinaryFile(monthSales.Key, monthSales.ToList());

                // そのまま送信処理へ
                try
                {
                    SendFile(filePath);
                    _db.WriteLog(1, Path.GetFileName(filePath), 1, "送信成功"); // 1:送信, 1:成功
                }
                catch (Exception ex)
                {
                    _db.WriteLog(1, Path.GetFileName(filePath), 2, ex.Message); // 2:失敗
                    Console.WriteLine($"送信失敗: {ex.Message}");
                }
            }
        }

        private string CreateBinaryFile(string aggDate, List<AggRow> data)
        {
            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
            string fileName = $"{_db.StoreCode}{aggDate}{timestamp}";
            string filePath = Path.Combine(_db.SndDir, fileName);

            using (var fs = new FileStream(filePath, FileMode.Create))
            using (var bw = new BinaryWriter(fs))
            {
                foreach (var row in data)
                {
                    bw.Write(ToBcd(_db.StoreCode, 4));
                    bw.Write(ToBcd(aggDate, 3));
                    bw.Write(ToBcd(row.ItemCode, 4));
                    bw.Write(BitConverter.GetBytes(row.Price).Reverse().ToArray());
                    bw.Write(BitConverter.GetBytes(row.Quantity).Reverse().ToArray());
                    bw.Write(BitConverter.GetBytes(row.Discount).Reverse().ToArray());
                    bw.Write(new byte[5]);
                }
            }
            return filePath;
        }

        // 数値をBCD形式のバイト配列に変換する
        private byte[] ToBcd(string value, int byteSize)
        {
            // 指定のバイト数に合わせて0埋め
            string padded = value.PadLeft(byteSize * 2, '0');
            byte[] bcd = new byte[byteSize];

            for (int i = 0; i < byteSize; i++)
            {
                int high = int.Parse(padded[i * 2].ToString());
                int low = int.Parse(padded[i * 2 + 1].ToString());
                bcd[i] = (byte)((high << 4) | low);
            }

            return bcd;
        }

        private List<AggRow> GetAggregatedSales(string fromYm, string toYm)
        {
            var list = new List<AggRow>();
            using (var conn = new SqlConnection(_db.ConnectionString)) // configの接続文字列
            {
                conn.Open();
                var sql = new StringBuilder();
                sql.Append("SELECT FORMAT(s.sale_date, 'yyyyMM') AS agg_date, s.item_code, m.price, ");
                sql.Append("SUM(s.quantity) AS total_quantity, SUM(s.discount) AS total_discount ");
                sql.Append($"FROM {_db.Schema}.sales s "); // configのスキーマ名
                sql.Append($"INNER JOIN {_db.Schema}.product_master m ON s.item_code = m.item_code ");
                sql.Append("WHERE FORMAT(s.sale_date, 'yyyyMM') BETWEEN @from AND @to ");
                sql.Append("GROUP BY FORMAT(s.sale_date, 'yyyyMM'), s.item_code, m.price ");

                using (var cmd = new SqlCommand(sql.ToString(), conn))
                {
                    cmd.Parameters.AddWithValue("@from", fromYm);
                    cmd.Parameters.AddWithValue("@to", toYm);
                    // ... (Readerの処理はそのまま)
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new AggRow
                            {
                                AggDate = reader["agg_date"].ToString(),
                                ItemCode = reader["item_code"].ToString(),
                                Price = Convert.ToInt32(reader["price"]),
                                Quantity = Convert.ToInt32(reader["total_quantity"]),
                                Discount = Convert.ToInt32(reader["total_discount"])
                            });
                        }
                    }
                }
            }
            return list;
        }

        private void SendFile(string localFilePath)
        {
            // 全て _db の設定値を使う
            var keyFile = new PrivateKeyFile(_db.SftpKeyPath);
            using (var sftp = new SftpClient(_db.SftpServer, _db.SftpUser, keyFile))
            {
                sftp.Connect();
                string remoteDir = $"/D:/SystemA/{_db.StoreCode}/rcv";
                using (var fileStream = new FileStream(localFilePath, FileMode.Open))
                {
                    sftp.UploadFile(fileStream, Path.Combine(remoteDir, Path.GetFileName(localFilePath)));
                }
                sftp.Disconnect();
            }

            // 送信成功後の移動先も config のパスをベースにする
            string archivePath = Path.Combine(_db.SndDir, "archive", Path.GetFileName(localFilePath));
            if (!Directory.Exists(Path.GetDirectoryName(archivePath))) Directory.CreateDirectory(Path.GetDirectoryName(archivePath));
            File.Move(localFilePath, archivePath, true);
        }
    }

    internal class AggRow
    {
        public string AggDate { get; set; } = "";
        public string ItemCode { get; set; } = "";
        public int Price { get; set; }
        public int Quantity { get; set; }
        public int Discount { get; set; }
    }

    public class DBUtil
    {
        public string ConnectionString { get; }
        public string Schema { get; }
        public string StoreCode { get; }
        public string SndDir { get; }
        public string RcvDir { get; }
        public string SftpServer { get; }
        public string SftpUser { get; }
        public string SftpKeyPath { get; }

        public DBUtil()
        {
            ConnectionString = $"Server={ConfigurationManager.AppSettings["DB_SERVER"]};Initial Catalog={ConfigurationManager.AppSettings["DB_NAME"]};User ID={ConfigurationManager.AppSettings["DB_USER"]};Password={ConfigurationManager.AppSettings["DB_PASS"]};Encrypt=True;TrustServerCertificate=False;";
            Schema = ConfigurationManager.AppSettings["DB_SCHEMA"];
            StoreCode = ConfigurationManager.AppSettings["STORE_CODE"];
            SndDir = ConfigurationManager.AppSettings["SND_DIR"];
            RcvDir = ConfigurationManager.AppSettings["RCV_DIR"];
            SftpServer = ConfigurationManager.AppSettings["SFTP_SERVER"];
            SftpUser = ConfigurationManager.AppSettings["SFTP_USER"];
            SftpKeyPath = ConfigurationManager.AppSettings["SFTP_KEY_PATH"];
        }

        public void WriteLog(int category, string fileName, int status, string message)
        {
            using (var conn = new SqlConnection(this.ConnectionString))
            {
                conn.Open();
                string sql = $@"INSERT INTO {this.Schema}.transmission_log (proc_datetime, category, file_name, status, message) VALUES (GETDATE(), @cat, @file, @stat, @msg)";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@cat", category);
                    cmd.Parameters.AddWithValue("@file", fileName);
                    cmd.Parameters.AddWithValue("@stat", status);
                    cmd.Parameters.AddWithValue("@msg", message);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
