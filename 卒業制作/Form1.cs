using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace 卒業制作
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            
            CSV_textBox.DragEnter += TextBox_DragEnter;

          
            CSV_textBox.DragDrop += TextBox_DragDrop;


            dataGridView1.CellDoubleClick += DataGridView1_CellDoubleClick;
        }

        /// <summary>
        /// ★★　クラス内で使用する変数・定数
        /// ///////////////////////////////////////////////////////////////////////////////////
        /// </summary>

        //　出力する設定ファイル名
        private static string rename_output_settingFileName;

        //　案件名を取得
        private static string projectName;


        // exeと同じ階層にあるテンプレート設定ファイルを読み込み
        private static readonly string exeDir = 
            Application.StartupPath;

        //　設定ファイルのテンプレートのフルパスを取得
        private static readonly string templatePath = 
            Path.Combine(exeDir, Column.defolt_settingFileName);




        // 最初にDataGridViewに表示する、
        // 設定ファイルのテンプレートをDictionary形式で取得
        // 
        private static readonly Dictionary<string,List<string>> settings = 
            SettingParser.ParseMultiple(templatePath);


        // DataGridViewにて編集した設定ファイルを保存するための変数
        private static readonly Dictionary<string, List<string>> settingsToSave
            = new Dictionary<string, List<string>>();



        // CSVファイルのフルパス
        private string csvPath;

        // CSVファイルのディレクトリ
        private string csvDir;

        // 出力ファイル名を取得
        string outputName;

        // 項番の順序を取得（:区切り）

        static string[] orderStr;

        static int[] columnOrder;

        // 文字コードを取得
        //static string encodingStr = settings["{文字コード}"].FirstOrDefault()?.ToLower();
        static string encodingStr;

        Encoding encoding;


        // CSVのヘッダーを格納する配列
        public string[] CsvHeaders { get; private set; }

        /// ///////////////////////////////////////////////////////////////////////////////////
        /// 


        // 設定ファイルを編集するボタンのイベントハンドラ
        private void button1_Click(object sender, EventArgs e)
        {
            // DataGridViewにテンプレート設定を表示
            ShowSettings(settings);


            // DataGridViewの各行をループして設定を収集
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[1].Value != null)
                {
                    string key = row.Cells[0].Value.ToString();
                    string value = row.Cells[1].Value.ToString();

                    if (!settingsToSave.ContainsKey(key))
                        settingsToSave[key] = new List<string>();

                    settingsToSave[key].Add(value);
                }
            }

           

            // 保存先の設定ファイルパス
            // 案件名が見つからない場合は初期値を設定

            projectName = SettingParser.GetSingleValue(settingsToSave, Column.column_projectName);

            if(string.IsNullOrWhiteSpace(projectName))
            {
                projectName = Column.defolt_output_settingFileName;
            }



            // CSVファイルのパスとディレクトリを取得
            csvPath = CSV_textBox.Text;

            csvDir = Path.GetDirectoryName(csvPath);



            // ファイル名に使えない文字を除去（Windowsのファイル名制限対策）
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                projectName = projectName.Replace(c.ToString(), "");
            }

            rename_output_settingFileName =
            $"{Column.timestamp}_{projectName}.txt";

            // 日付を付加したファイル名にする
            string outputSettingPath = 
                Path.Combine(csvDir, rename_output_settingFileName);

            // 設定ファイルを保存
            SaveSettings(settingsToSave, outputSettingPath);
            
        }

        // CSVファイルを編集するボタン
        // 新しい設定ファイルを読み込んでCSVを編集・保存するボタンのイベントハンドラ
        private void button_CSV_Click(object sender, EventArgs e)
        {
            // 文字コードを取得
            encoding = GetEncoding();

                     
            LoadCsvHeaders(); // ヘッダーを読み込む

            ////　CSVと同じフォルダにある設定ファイルを使用
          
            string editedSettingPath = 
                Path.Combine(csvDir, rename_output_settingFileName);

            // 設定ファイルを読み込む
            var settings = SettingParser.ParseMultiple(editedSettingPath);



            // 列順変更のロジック

            //　項目入れ替えの順序を取得
            orderStr =
            SettingParser.GetValues
            (settingsToSave,
                Column.column_exColumn).FirstOrDefault()?.Split(':');

            columnOrder = orderStr?.Select(s => int.Parse(s)).ToArray() ?? new int[0];


            ColumnReorderDelegate reorder = (row, order) => order.Select(i => row[i]).ToArray();

            // CSVを編集して保存

            //　出力するファイル名を取得
            outputName =
            SettingParser.GetSingleValue(settingsToSave, Column.column_outFileName);


           


            CsvEditor.EditCsv(csvPath, Path.Combine(csvDir, outputName), 
                columnOrder, encoding, reorder);

            MessageBox.Show("CSVの編集と保存が完了しました。", 
                "完了", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        //　文字コードを返す処理

        private Encoding GetEncoding()
        {
            encodingStr = SettingParser.GetValues
           (settingsToSave,
               Column.column_mojiCord).FirstOrDefault()?.ToLower();

            encoding = encodingStr switch
            {
                "utf-16" => Encoding.Unicode,
                "shift_jis" => Encoding.GetEncoding("shift_jis"),
                "utf-8" => Encoding.UTF8,
                _ => Encoding.UTF8 // デフォルト
            };

            return encoding;
        }

        // DataGridViewに設定を表示
        private void ShowSettings(Dictionary<string, List<string>> settings)
        {
            var table = new DataTable();
            table.Columns.Add("項目");
            table.Columns.Add("値");

            foreach (var kv in settings)
            {
                string combinedValue = string.Join(", ", kv.Value);
                table.Rows.Add(kv.Key, combinedValue);
            }

            dataGridView1.DataSource = table;
        }

        // 設定ファイルを保存
        public static void SaveSettings(Dictionary<string, List<string>> settings, string path)
        {
            using (var writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                foreach (var kv in settings)
                {
                    foreach (var value in kv.Value)
                        writer.WriteLine($"{kv.Key}:{value}");
                }
            }
        }

        // CSVのヘッダーを読み込むメソッド
        private void LoadCsvHeaders()
        {           
            var firstLine = File.ReadLines(csvPath, encoding).FirstOrDefault();
            CsvHeaders = firstLine?.Split(',') ?? new string[0];
        }



        // ドラッグアンドドロップのイベントハンドラ
        private void TextBox_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop)
                ? DragDropEffects.Copy
                : DragDropEffects.None;
        }

        private void TextBox_DragDrop(object sender, DragEventArgs e)
        {
            string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
            if (files.Length > 0 && sender is TextBox target)
                target.Text = files[0];
        }






        // DataGridViewのセルがダブルクリックされたときのイベントハンドラ
        private void DataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            encoding = GetEncoding(); // 文字コードを取得

            LoadCsvHeaders(); // ヘッダーを読み込む


            // 行と列のインデックスが有効か確認
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // ダブルクリックされた行の「項目（キー）」を取得
            string key = dataGridView1.Rows[e.RowIndex].Cells[0].Value?.ToString();

            // 例：特定のキーに対して編集フォームを表示
            if (key == Column.column_exColumn)
            {
                var value = dataGridView1.Rows[e.RowIndex].Cells[1].Value?.ToString();

                var editForm = new EditSettingForm(key, value,CsvHeaders); // ← 別フォームに渡す

                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    // 編集後の値を反映
                    dataGridView1.Rows[e.RowIndex].Cells[1].Value = editForm.EditedValue;
                }
            }
        }

    }

 
}