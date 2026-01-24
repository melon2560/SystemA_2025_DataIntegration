using log4net;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Management
{
    public partial class Transmission : Form
    {
        public Transmission()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                var fromYm = new DateTime(dtpFrom.Value.Year, dtpFrom.Value.Month, 1);
                var toYm = new DateTime(dtpTo.Value.Year, dtpTo.Value.Month, 1);

                if (fromYm > toYm)
                {
                    MessageBox.Show("期間の指定が不正です。開始年月は終了年月以下にしてください。");
                    return;
                }

                bool anyCategory = chkSnd.Checked || chkRcv.Checked || chkProcessed.Checked || chkUnprocessed.Checked;

                if (!anyCategory)
                {
                    MessageBox.Show("分類/ステータスは1つ以上選択してください。");
                    return;
                }

                var cond = new TransmissionSearchCondition
                {
                    From = dtpFrom.Value,
                    To = dtpTo.Value,
                    Snd = chkSnd.Checked,
                    Rcv = chkRcv.Checked,
                    Processed = chkProcessed.Checked,
                    Unprocessed = chkUnprocessed.Checked
                };

                // DBからデータを取得する
                var rows = GetLogs(cond);
                BindGrid(rows);
                btnRefresh.Enabled = true;

                // データ件数に応じたメッセージ表示
                if (rows.Count == 0)
                {
                    MessageBox.Show("該当するデータが見つかりませんでした。");
                }
                else
                {
                    MessageBox.Show($"検索が完了しました。({rows.Count}件)");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"エラーが発生しました。\n{ex.Message}");
                LogTrans.logger.Error(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            var first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFrom.Value = first;
            dtpTo.Value = first;

            chkSnd.Checked = true;
            chkRcv.Checked = true;
            chkProcessed.Checked = true;
            chkUnprocessed.Checked = true;
        }

        private List<LogRow> GetLogsDummy(TransmissionSearchCondition cond)
        {
            var all = new List<LogRow>();
            DateTime cur = cond.From.Date;
            DateTime end = cond.To.Date;
            int serial = 1;

            while (cur <= end)
            {
                for (int i = 0; i < 4; i++)
                {
                    bool isSend = (i % 2 == 0);
                    bool isProcessed = (i < 2);
                    DateTime logTime = cur.AddHours(9).AddMinutes(i * 10);

                    all.Add(new LogRow
                    {
                        ProcDateTime = logTime.ToString("yyyy/MM/dd HH:mm:ss"),
                        Category = isSend ? "送信" : "受信",
                        Status = isProcessed ? "成功" : "失敗",
                        FileName = string.Format("{0}_{1:yyyyMMdd_HHmmss}_{2:000}.csv", isSend ? "SND" : "RCV", logTime, serial),
                        Message = isProcessed ? "正常完了(Dummy)" : "エラー(Dummy)"
                    });
                    serial++;
                }
                cur = cur.AddDays(1);
            }

            return all.Where(r =>
                ((cond.Snd && r.Category == "送信") || (cond.Rcv && r.Category == "受信")) &&
                ((cond.Processed && r.Status == "成功") || (cond.Unprocessed && r.Status == "失敗"))
            ).ToList();
        }

        private List<LogRow> GetLogsFromDb(TransmissionSearchCondition cond)
        {
            var logs = new List<LogRow>();
            var db = new DBUtil();

            using (var conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();
                var sql = new StringBuilder();
                sql.Append($"SELECT proc_datetime, category, file_name, status, message FROM {db.Schema}.transmission_log WHERE 1=1 ");
                sql.Append("AND proc_datetime >= @start AND proc_datetime <= @end ");

                if (cond.Snd != cond.Rcv)
                    sql.Append(cond.Snd ? "AND category = 1 " : "AND category = 2 ");

                if (cond.Processed != cond.Unprocessed)
                    sql.Append(cond.Processed ? "AND status = 1 " : "AND status = 2 ");

                sql.Append("ORDER BY proc_datetime DESC");

                using (var cmd = new SqlCommand(sql.ToString(), conn))
                {
                    var startOfMonth = new DateTime(cond.From.Year, cond.From.Month, 1);
                    var endOfMonth = new DateTime(cond.To.Year, cond.To.Month, 1).AddMonths(1).AddSeconds(-1);
                    cmd.Parameters.AddWithValue("@start", startOfMonth);
                    cmd.Parameters.AddWithValue("@end", endOfMonth);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            logs.Add(new LogRow
                            {
                                ProcDateTime = reader.GetDateTime(0).ToString("yyyy/MM/dd HH:mm:ss"),
                                Category = reader.GetInt32(1) == 1 ? "送信" : "受信",
                                FileName = reader.GetString(2),
                                Status = reader.GetInt32(3) == 1 ? "成功" : "失敗",
                                Message = reader.GetString(4)
                            });
                        }
                    }
                }
            }
            return logs;
        }

        private void BindGrid(List<LogRow> rows)
        {
            dgvTransmission.Rows.Clear();

            foreach (var r in rows)
            {
                dgvTransmission.Rows.Add(
                    r.ProcDateTime,
                    r.Category,
                    r.FileName,
                    r.Status,
                    r.Message
                );
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            btnSearch_Click(sender, e);
        }

        private void RefreshLogGrid()
        {
            try
            {
                var cond = new TransmissionSearchCondition
                {
                    From = dtpFrom.Value,
                    To = dtpTo.Value,
                    Snd = chkSnd.Checked,
                    Rcv = chkRcv.Checked,
                    Processed = chkProcessed.Checked,
                    Unprocessed = chkUnprocessed.Checked
                };
                BindGrid(GetLogs(cond));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"ログの取得に失敗しました: {ex.Message}");
            }
        }

        private void Transmission_Load(object sender, EventArgs e)
        {
            dgvTransmission.AllowUserToAddRows = false;
            AdjustGridHeightTo10Rows();
        }

        private void AdjustGridHeightTo10Rows()
        {
            const int visibleRows = 10;
            int rowHeight = dgvTransmission.RowTemplate.Height;
            int headerHeight = dgvTransmission.ColumnHeadersVisible ? dgvTransmission.ColumnHeadersHeight : 0;
            dgvTransmission.Height = headerHeight + (rowHeight * visibleRows) + 2;
        }

        private List<LogRow> GetLogs(TransmissionSearchCondition cond)
        {
            // 本番
            // return GetLogsFromDb(cond);

            return GetLogsDummy(cond);
        }

        private class TransmissionSearchCondition
        {
            public DateTime From { get; set; }
            public DateTime To { get; set; }
            public bool Snd { get; set; }
            public bool Rcv { get; set; }
            public bool Processed { get; set; }
            public bool Unprocessed { get; set; }
        }
    }

    public class LogTrans
    {
        static public ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().Name);
    }

    public class LogRow
    {
        public string ProcDateTime { get; set; } = "";
        public string Category { get; set; } = "";
        public string FileName { get; set; } = "";
        public string Status { get; set; } = "";
        public string Message { get; set; } = "";
    }
}