using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using log4net;
using System.Configuration;
using Microsoft.Data.SqlClient;

[assembly: log4net.Config.XmlConfigurator(ConfigFile = "log4net.config", Watch = true)]

namespace Management
{
    public partial class SalesData : Form
    {
        public SalesData()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            var first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpFrom.Value = first;
            dtpTo.Value = first;

            chkFood.Checked = true;
            chkDevice.Checked = true;
            chkDailyNecessities.Checked = true;
            chkOtherItems.Checked = true;

            txtItemNumber.Text = "";
            txtItemName.Text = "";
        }

        private void txtItemNumber_Enter(object sender, EventArgs e)
        {
            txtItemNumber.SelectAll();
        }

        private void txtItemNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 0～9と、バックスペース以外の時は無効にする
            if ((e.KeyChar < '0' || '9' < e.KeyChar) && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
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

                bool anyCategory = chkFood.Checked || chkDevice.Checked || chkDailyNecessities.Checked || chkOtherItems.Checked;

                if (!anyCategory)
                {
                    MessageBox.Show("商品分類は1つ以上選択してください。");
                    return;
                }

                string itemNo = txtItemNumber.Text.Trim();
                if (itemNo.Length > 0)
                {
                    if (itemNo.Length > 5 || !itemNo.All(char.IsDigit))
                    {
                        MessageBox.Show("商品番号は半角数字5桁以内で入力してください。");
                        return;
                    }
                }

                dgvSales.Rows.Clear();

                // 本来は検索条件を使ってDBから取得する。
                // 今はダミーデータで代替する。
                var cond = new SearchCondition
                {
                    FromYm = fromYm,
                    ToYm = toYm,
                    Food = chkFood.Checked,
                    Device = chkDevice.Checked,
                    DailyNecessities = chkDailyNecessities.Checked,
                    OtherItems = chkOtherItems.Checked,
                    ItemNo = txtItemNumber.Text.Trim(),
                    ItemName = txtItemName.Text.Trim(),
                };

                var rows = GetSales(cond);
                BindGrid(rows);

                btnSend.Enabled = true;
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

                LogSales.logger.Error(ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            btnSearch_Click(sender, e);
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "売上データ送信では、期間以外の検索条件は反映されません。\n送信を実行しますか？",
                "確認",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // 開始年月・終了年月（yyyyMM）
                string fromYm = dtpFrom.Value.ToString("yyyyMM");
                string toYm = dtpTo.Value.ToString("yyyyMM");

                // バッチ起動設定
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "Transmission.bat",
                    Arguments = $"1 {fromYm} {toYm}",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var process = System.Diagnostics.Process.Start(psi))
                {
                    if (process == null)
                    {
                        throw new Exception("バッチを起動できませんでした。");
                    }

                    // 終了待ち
                    process.WaitForExit();

                    // リターンコード判定
                    if (process.ExitCode == 0)
                    {
                        MessageBox.Show("売上データの送信が正常に完了しました。");
                    }
                    else
                    {
                        MessageBox.Show("売上データの送信中にエラーが発生しました。");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("売上データ送信処理で例外が発生しました。");
                LogSales.logger.Error(ex.Message);
            }
        }

        private void SalesData_Load(object sender, EventArgs e)
        {
            const int visibleRows = 15;

            // 1行の高さ（22）
            int rowHeight = dgvSales.RowTemplate.Height;

            // ヘッダーが表示されている場合はその高さも足す
            int headerHeight = dgvSales.ColumnHeadersVisible ? dgvSales.ColumnHeadersHeight : 0;

            int padding = 2;

            // 15行が見える高さにする
            dgvSales.Height = headerHeight + (rowHeight * visibleRows) + padding;
        }

        /// <summary>
        /// ダミーデータ用クラス
        /// </summary>
        private class SaleRow
        {
            public DateTime SaleDate { get; set; }
            public string Category { get; set; } = "";
            public string ItemNo { get; set; } = "";
            public string ItemName { get; set; } = "";
            public int Quantity { get; set; }
            public int Discount { get; set; }
            public int Total { get; set; }
        }

        /// <summary>
        /// 検索条件用クラス
        /// </summary>
        private class SearchCondition
        {
            public DateTime FromYm { get; set; }   // 月初（yyyy/MM/01）
            public DateTime ToYm { get; set; }     // 月初（yyyy/MM/01）
            public bool Food { get; set; }
            public bool Device { get; set; }
            public bool DailyNecessities { get; set; }
            public bool OtherItems { get; set; }
            public string ItemNo { get; set; } = "";
            public string ItemName { get; set; } = "";
        }

        private List<SaleRow> GetSales(SearchCondition cond)
        {
            // ダミーを返す
            return GetSalesDummy(cond);

            // return GetSalesFromDb(cond);
        }

        private List<SaleRow> GetSalesFromDb(SearchCondition cond)
        {
            var rows = new List<SaleRow>();
            var db = new DBUtil();

            using (var conn = new SqlConnection(db.ConnectionString))
            {
                conn.Open();

                var sql = new StringBuilder();
                sql.Append("SELECT s.sale_date, s.item_code, p.item_name, s.quantity, s.discount, ");
                sql.Append("(m.price * s.quantity - s.discount) as total_price ");
                sql.Append($"FROM {db.Schema}.sales s ");
                sql.Append($"INNER JOIN {db.Schema}.product_master m ON s.item_code = m.item_code ");
                sql.Append($"INNER JOIN {db.Schema}.product_name p ON s.item_code = p.item_code ");
                sql.Append("WHERE s.sale_date BETWEEN @from AND @to ");

                if (!string.IsNullOrWhiteSpace(cond.ItemNo))
                {
                    sql.Append("AND s.item_code LIKE @itemNo + '%' ");
                }

                using (var cmd = new SqlCommand(sql.ToString(), conn))
                {
                    cmd.Parameters.AddWithValue("@from", cond.FromYm);
                    cmd.Parameters.AddWithValue("@to", cond.ToYm.AddMonths(1).AddDays(-1));

                    if (!string.IsNullOrWhiteSpace(cond.ItemNo))
                    {
                        cmd.Parameters.AddWithValue("@itemNo", cond.ItemNo);
                    }

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            rows.Add(new SaleRow
                            {
                                SaleDate = reader.GetDateTime(0),
                                ItemNo = reader.GetString(1),
                                ItemName = reader.GetString(2),
                                Quantity = reader.GetInt32(3),
                                Discount = reader.GetInt32(4),
                                Total = reader.GetInt32(5)
                            });
                        }
                    }
                }
            }
            return rows;
        }

        private List<SaleRow> GetSalesDummy(SearchCondition cond)
        {
            // まずは「元データ」を作る（ここが将来DBに置き換わる部分）
            var all = new List<SaleRow>();

            // cond.FromYm～cond.ToYm の範囲の中でダミー作成
            // 月単位の検索なので、範囲の各月からデータを作る
            DateTime cur = cond.FromYm;
            int serial = 1;

            while (cur <= cond.ToYm)
            {
                // 各月に6件ずつ作る（増減OK）
                for (int i = 0; i < 6; i++) 
                {
                    string category = (i % 4) switch
                    {
                        0 => "食品",
                        1 => "機器",
                        2 => "日用品",
                        _ => "その他",
                    };

                    var qty = (i % 5) + 1;
                    var discount = (i % 3) * 100;
                    var total = 1000 * qty - discount;

                    all.Add(new SaleRow
                    {
                        SaleDate = cur.AddDays(i),          // 月初から数日ずらす
                        Category = category,
                        ItemNo = $"A{serial:0000}",
                        ItemName = $"ダミー商品{serial}",
                        Quantity = qty,
                        Discount = discount,
                        Total = total,
                    });

                    serial++;
                }

                cur = cur.AddMonths(1);
            }

            // ここから「検索条件で絞り込み」
            IEnumerable<SaleRow> q = all;

            // 商品分類（OR）
            q = q.Where(r =>
                (cond.Food && r.Category == "食品") ||
                (cond.Device && r.Category == "機器") ||
                (cond.DailyNecessities && r.Category == "日用品") ||
                (cond.OtherItems && r.Category == "その他")
            );

            // 商品番号（前方一致にしておくと分かりやすい）
            if (!string.IsNullOrWhiteSpace(cond.ItemNo))
            {
                q = q.Where(r => r.ItemNo.StartsWith(cond.ItemNo, StringComparison.OrdinalIgnoreCase));
            }

            // 商品名（部分一致）
            if (!string.IsNullOrWhiteSpace(cond.ItemName))
            {
                q = q.Where(r => r.ItemName.Contains(cond.ItemName, StringComparison.OrdinalIgnoreCase));
            }

            // 日付順で並べる
            return q.OrderBy(r => r.SaleDate).ToList();
        }

        private void BindGrid(List<SaleRow> rows)
        {
            dgvSales.Rows.Clear();

            foreach (var r in rows)
            {
                dgvSales.Rows.Add(
                    r.SaleDate.ToString("yyyy/MM/dd"),
                    r.Category,
                    r.ItemNo,
                    r.ItemName,
                    r.Quantity,
                    r.Discount,
                    r.Total
                );
            }
        }
    }

    /// <summary>
    /// ログ出力用クラス
    /// </summary>
    public class LogSales()
    {
        static public ILog logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().Name);
    }

    public class DBUtil
    {
        public string ConnectionString { get; }
        public string Schema { get; }
        public string StoreCode { get; }

        public DBUtil()
        {
            string server = ConfigurationManager.AppSettings["DB_SERVER"];
            string user = ConfigurationManager.AppSettings["DB_USER"];
            string pass = ConfigurationManager.AppSettings["DB_PASS"];
            string db = ConfigurationManager.AppSettings["DB_NAME"];

            this.Schema = ConfigurationManager.AppSettings["DB_SCHEMA"];
            this.StoreCode = ConfigurationManager.AppSettings["STORE_CODE"];

            // 接続文字列を組み立て
            this.ConnectionString = $"Server={server};Initial Catalog={db};User ID={user};Password={pass};Encrypt=True;TrustServerCertificate=False;";
        }
    }
}
