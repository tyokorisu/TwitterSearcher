using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using CoreTweet;
using CoreTweet.Streaming;

namespace TwitterSearcher
{
    public partial class Form1 : Form
    {

        bool autoCopyFlag = false;

        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// TwitterのAPIキーを入れておく
        /// </summary>
        private const string c_ConsumerKey = "";
        private const string c_ConsumerSecretKey = "";
        private const string c_AccessToken = "";
        private const string c_AccessSecret = "";

        /// <summary>非同期処理に終わりを通知するために使う</summary>
        private System.Threading.CancellationTokenSource cancelSrc;

        /// <summary>
        /// フィルターされたストリーミングを受け取ってよく分からないOfTypeとSelectする（無いと動かない）
        /// そしてlistview1の0番に突っ込み続ける
        /// </summary>
        private Task FilterTweetAsync()
        {
            return Task.Run(() =>
            {
                var tokens = Tokens.Create(c_ConsumerKey, c_ConsumerSecretKey, c_AccessToken, c_AccessSecret);
                //search/tweetを利用するやり方
                var result = tokens.Search.Tweets(q: "Lv200 アーカーシャ");
                
                //statuses/filterを利用するやり方
                                /*
                var result = tokens.Streaming.Filter(track: "Lv200 アーカーシャ, Lvl 200 Akasha")
                                             .OfType<StatusMessage>()
                                             .Select(x => x.Status);
                */
                    foreach (var value in result)
                    {
                        // キャンセルされたら終了
                        if (this.cancelSrc.Token.IsCancellationRequested)
                            break;

                        // 文字検索は先にやっちゃう
                        string matchStr = System.Text.RegularExpressions.Regex.Match(
                            value.Text, "[A-Z0-9]{8,8}").ToString();

                        // 非同期処理の中で画面のコントロールを直接触ってはいけないってお約束があるから
                        // Invokeというおまじないを唱えた中で、リスト追加処理を行う・・・
                        this.Invoke(new Action(() => this.listView1.Items.Insert(0, matchStr)));
						if (autoCopyFlag)
						{
                            this.Invoke(new Action(() => Clipboard.SetText(listView1.Items[0].Text)));
                        }

                        // 非同期にしてればInsertした時点で画面の更新処理が走るからRefreshはいらない
                        //listView1.Refresh();
                    }

            });
        }



        /// <summary>
        /// ストリーミング開始ボタン。全部出来たら開始⇔停止を1ボタンで出来るようにする予定
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
		private async void buttonStart_Click(object sender, EventArgs e)
        {
            // 非同期処理中に二度押し厳禁（非同期だと処理中に何度でも押せちゃう）
            this.buttonStart.Enabled = false;

            // キャンセルトークンを初期化
            this.cancelSrc = new System.Threading.CancellationTokenSource();

            // 非同期で受信開始
            await FilterTweetAsync();    // ←非同期処理が終わるまでここで "他のイベント処理をしつつ" 一時停止（それがawait）

            // ↓は非同期処理が終わったあとに処理される

            // 非同期処理が終わったから押してヨシ
            this.buttonStart.Enabled = true;
        }
        
        /// <summary>
        /// Listviewの0番目に入ってるテキストをコピーするボタン
        /// 本当はListviewをクリック→クリックしたインデックスに入ってるテキストをクリップボードにコピー
        /// ってやりたかったけど今は見当がつかない！
        /// 
        /// ↑listView1.SelectedItems？
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
		private void buttonCopy_Click(object sender, EventArgs e)
        {

            if (listView1.Items[0].Text == "")
                return;
            Clipboard.SetText(listView1.Items[0].Text);
            listView1.Items[0].BackColor = Color.Gray;
        }

		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
            Properties.Settings.Default.F1Location = this.Location;
            Properties.Settings.Default.Save();
        }

        /// <summary>
        /// listviewをDetail表示にする時はカラムが無いとダメらしいからそのために用意
        /// ↓なんかparamが勝手にいっぱい出てきた！
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            listView1.View = View.Details;
            listView1.Columns.Add("", 80, HorizontalAlignment.Left);
            buttonAutoCopy.Text = "自動コピー\nOFF";
            this.Location = Properties.Settings.Default.F1Location;

            //コンボボックスに初期値を追加
            /*
            comboBox1.Items.Add("アーカーシャ");
            comboBox1.Items.Add("アルバハN");
            comboBox1.Items.Add("つよバハ");
            */
        }

        private Point mousePoint;

        //Form1のMouseDownイベントハンドラ
        //マウスのボタンが押されたとき
        private void Form1_MouseDown(object sender,
            System.Windows.Forms.MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                //位置を記憶する
                mousePoint = new Point(e.X, e.Y);
            }
        }

        //Form1のMouseMoveイベントハンドラ
        //マウスが動いたとき
        private void Form1_MouseMove(object sender,
            System.Windows.Forms.MouseEventArgs e)
        {
            if ((e.Button & MouseButtons.Left) == MouseButtons.Left)
            {
                this.Left += e.X - mousePoint.X;
                this.Top += e.Y - mousePoint.Y;
                //または、つぎのようにする
                //this.Location = new Point(
                //    this.Location.X + e.X - mousePoint.X,
                //    this.Location.Y + e.Y - mousePoint.Y);
            }
        }

		private void ButtonAutoCopy(object sender, EventArgs e)
		{
			if (autoCopyFlag)
			{
                autoCopyFlag = false;
                buttonAutoCopy.Text = "自動コピー\nOFF";
                buttonAutoCopy.BackColor = Color.FromArgb(0, 18, 23);
            }
			else
			{
                autoCopyFlag = true;
                buttonAutoCopy.Text = "自動コピー\nON";
                buttonAutoCopy.BackColor = Color.MidnightBlue;
            }
		}

		private void ButtonEnd_Click(object sender, EventArgs e)
		{
            // キャンセルを通知
            this.cancelSrc.Cancel();
            Close();
        }

		private void buttonStop_Click(object sender, EventArgs e)
		{
            if(!buttonStart.Enabled)
            this.cancelSrc.Cancel();

            this.buttonStart.Enabled = true;
        }
	}
    
}