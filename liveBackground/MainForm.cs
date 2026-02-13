using Microsoft.Win32;
using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace liveBackground
{
    public partial class MainForm : Form
    {
        string[] files = new string[0];
        readonly string[] filters = { "bmp", "jpg", "png" };

        string old_back_ground = "";
        string output_images_path = Directory.GetCurrentDirectory() + "\\workPack";
        
        int fps = 0;

        [DllImport("kernel32.dll")]
        private static extern void AllocConsole();
        [DllImport("kernel32.dll")]
        private static extern void FreeConsole();
        public MainForm()
        {
            InitializeComponent();
            object value = Registry.GetValue
                (
                    "HKEY_CURRENT_USER\\Control Panel\\Desktop",
                    "WallPaper",
                    null
                );
            if (value != null)
                old_back_ground = (string)value;
            //AllocConsole();
            SplitGifFromImages("C:\\Users\\Hrapraiter\\Desktop\\flip_cat.gif");
            imagePathsLoad();
        }
        int iterable_index = 0;
        private void timeFrameUpdate_Tick(object sender, EventArgs e)
        {
            if (iterable_index >= files.Length) iterable_index = 0;
            SetBackgoundImage(files[iterable_index]);
            iterable_index++;
        }
        

        private void imagePathsLoad() 
        {
            files = Directory.GetFiles(output_images_path)
                             .Where(path => filters.Contains(path.Split('.').Last()))
                             .ToArray();
            for(int i = 0; i < files.Length; i++) 
            {
                int value = int.Parse(new string(files[i].Split('\\').Last().Where(elem => char.IsDigit(elem)).ToArray()));
                if (i != value)
                {
                    string temp = files[value];
                    files[value] = files[i];
                    files[i] = temp;
                    i--;
                }
            }
            if (files.Length <= 0) 
            {
                MessageBox.Show("Error empty workPath or don't Exists { .bmp , .jpg , .png } files");
                Close();
            }
            foreach(string file in files) 
            {
                Console.WriteLine($"Load : {file}");
            }
            fps = files.Length >= 60 ? 60 : files.Length;

            timeFrameUpdate.Interval = 1000 / fps;
            timeFrameUpdate.Enabled = true;
        }

        private void SplitGifFromImages(string gifPath) 
        {
            if (Directory.Exists(output_images_path))
                Directory.CreateDirectory(output_images_path);
            else 
            {
                string[] files = Directory.GetFiles(output_images_path);
                foreach (string file in files)
                    Directory.Delete(file);
            }

            FileStream fileS = new FileStream(gifPath, FileMode.Open, FileAccess.Read);
            
            Image gifImage = Image.FromStream(fileS); 

            if (!ImageAnimator.CanAnimate(gifImage))return;

            FrameDimension dimension = new FrameDimension(gifImage.FrameDimensionsList[0]);
            int frameCount = gifImage.GetFrameCount(dimension);

            for(int i = 0; i < frameCount; ++i) 
            {
                gifImage.SelectActiveFrame(dimension, i);

                Bitmap frameBitmap = new Bitmap(gifImage);

                string outputPath = Path.Combine(output_images_path, $"frame_{i}.png");
                frameBitmap.Save(outputPath, ImageFormat.Png);

                frameBitmap.Dispose();
            }

            gifImage.Dispose();
            fileS.Dispose();
        }
        
        const int SPI_DESKWALLPAPER = 20;
        const int SPIF_UPDATEINIFILE = 0x01;
        const int SPIF_SENDWININICHANGE = 0x02;

        [DllImport("user32.dll", EntryPoint = "SystemParametersInfoW", CharSet = CharSet.Unicode)]
        static extern int SystemParametrsInfo(int uAction, int uParam, string lpvParam, int fuWinIni);
        private void SetBackgoundImage(string pathImage)
        {
            
            RegistryKey key = Registry.CurrentUser.OpenSubKey("Control Panel\\Desktop", true);
            key.SetValue("WallPaper", pathImage);
            key.Dispose();
            SystemParametrsInfo
                (
                    SPI_DESKWALLPAPER,
                    0,
                    pathImage,
                    SPIF_UPDATEINIFILE | SPIF_SENDWININICHANGE
                );

        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SetBackgoundImage(Environment.GetFolderPath(Environment.SpecialFolder.Desktop) + "\\боль.png");
            //FreeConsole();
        }

        
    }
}
