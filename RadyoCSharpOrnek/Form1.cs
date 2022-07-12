using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RadyoCSharpOrnek
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
       

        

        private void Button1_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.URL = "http://46.20.3.201:80/";
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.URL = " http://46.20.3.204/";
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.URL = "http://91.232.174.18:8000/Stream";
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.URL = "http://46.20.7.125/";
        }

        private void Button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Button6_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.URL = " https://moondigitalmaster.radyotvonline.net/kafaradyo/playlist.m3u8";
        }

        private void Button7_Click(object sender, EventArgs e)
        {
            axWindowsMediaPlayer1.URL = "https://ssl4.radyotvonline.com/radyohome/radyosporhome.stream_aac/playlist.m3u8";
        }
    }

       
 }

