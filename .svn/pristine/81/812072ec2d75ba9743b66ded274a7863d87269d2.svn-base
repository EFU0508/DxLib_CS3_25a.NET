class Program
{
    static void Main(string[] args)
    {
        ////Mutex名を決める（必ずアプリケーション固有の文字列に変更すること！）
        //string path = System.Windows.Forms.Application.ExecutablePath;
        //string mutexName = System.IO.Path.GetFileNameWithoutExtension(path);
        ////Mutexオブジェクトを作成する
        //System.Threading.Mutex mutex = new System.Threading.Mutex(false, mutexName);
        //bool hasHandle = false;

        //try
        //{
        //    try
        //    {
        //        //ミューテックスの所有権を要求する
        //        hasHandle = mutex.WaitOne(0, false);
        //    }
        //    //.NET Framework 2.0以降の場合
        //    catch (System.Threading.AbandonedMutexException)
        //    {
        //        //別のアプリケーションがミューテックスを解放しないで終了した時
        //        hasHandle = true;
        //    }
        //    //ミューテックスを得られたか調べる
        //    if (hasHandle == false)
        //    {
        //        //得られなかった場合は、すでに起動していると判断して終了
        //        MessageBox.Show("多重起動はできません。");
        //        return;
        //    }

        //    Form form = new LoginForm();
        //    DialogResult dr = form.ShowDialog();
        //    form.Dispose();
        //    form = null;

        //    if (dr == DialogResult.OK)
        //    {
                using (Scenario.GameStart gameStart = new Scenario.GameStart())
                {
                    gameStart.Run();
                }
        //    }

        //    //restartingがTrueの場合は終了前に起動する
        //    if (restarting)
        //    {
        //        System.Diagnostics.Process.Start(Application.ExecutablePath);
        //    }
        //}
        //finally
        //{
        //    if (hasHandle)
        //    {
        //        //ミューテックスを解放する
        //        mutex.ReleaseMutex();
        //    }
        //    mutex.Close();
        //}
    }

    //private static bool restarting = false;

    ///// <summary>
    ///// アプリケーションを再起動する
    ///// </summary>
    //public static void RestartApplication()
    //{
    //    //restartingをTrueにして、アプリケーションを終了させる
    //    restarting = true;
    //    Application.Exit();
    //}
}