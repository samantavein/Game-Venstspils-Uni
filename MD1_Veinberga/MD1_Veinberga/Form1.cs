using SharpGL;
using SharpGL.SceneGraph;
using SharpGL.SceneGraph.Assets;
using SharpGL.WPF;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using WMPLib;

using System.Media;
using static System.Net.Mime.MediaTypeNames;
using MD1_Veinberga.Properties;

// AUTORS: SAMANTA VEINBERGA 3ITB

namespace MD1_Veinberga
{
    public partial class Form1 : Form
    {

        float X = 0.0f;
        float Y = 0.0f;
        float X_dzivibas = -4f;
        float Y_dzivibas = 2f;
        public static int uzbrucejuSkaits = 50; 
        public static int Punkti = 0;
        public static int izniciantiePretinieki = 0;
        static int Dzivibas = 5;

        public Form1()
        {
            InitializeComponent();
        }

        // Muuzikas pievienosanai nemts piemeers no github linka: https://github.com/ptrusted/Badai-Angkasa
        WindowsMediaPlayer MediaPlayerTheme;
        IWMPMedia ThemeSound1;


        Texture SpeletajsTexture = new Texture();
        Texture UzbrucejsTexture = new Texture();
        Texture SimbolsTexture = new Texture();
        Texture DzivibasTexture = new Texture();
        Texture ZaudetsTexture = new Texture();
        Texture UzvaretsTexture = new Texture();
        OpenGL gl;
        
        Speletajs sp = new Speletajs();
        public static List <Uzbrucejs> uzbrucejuSaraksts = new List<Uzbrucejs>();

        private void openGLControl1_OpenGLInitialized(object sender, EventArgs e)
        {

        }

        private void openGLControl1_Load(object sender, EventArgs e)
        {
            gl = this.openGLControl1.OpenGL;

            MediaPlayerTheme = new WindowsMediaPlayer();
            MediaPlayerTheme.settings.autoStart = true;
            ThemeSound1 = MediaPlayerTheme.newMedia(@"C:\Users\saman\OneDrive\Dators\Fairytale.wav");
            MediaPlayerTheme.currentMedia = ThemeSound1;

            SpeletajsTexture.Create(gl, @"C:\Users\saman\OneDrive\Dators\shrek_PNG5 - kopija.bmp");
            UzbrucejsTexture.Create(gl, @"C:\Users\saman\OneDrive\Dators\shrek_baby.bmp");
            SimbolsTexture.Create(gl, @"C:\Users\saman\OneDrive\Dators\square.png");
            DzivibasTexture.Create(gl, @"C:\Users\saman\OneDrive\Dators\Heart.png");
            ZaudetsTexture.Create(gl, @"C:\Users\saman\OneDrive\Dators\lose.bmp");
            UzvaretsTexture.Create(gl, @"C:\Users\saman\OneDrive\Dators\win.png");

        }

        private void openGLControl1_OpenGLDraw(object sender, SharpGL.RenderEventArgs args)
        {
            OpenGL gl = this.openGLControl1.OpenGL;
            gl.Enable(OpenGL.GL_TEXTURE_2D);
            gl.Clear(OpenGL.GL_COLOR_BUFFER_BIT | OpenGL.GL_DEPTH_BUFFER_BIT);
            gl.LoadIdentity();
            gl.Enable(OpenGL.GL_BLEND);
            gl.BlendFunc(OpenGL.GL_SRC_ALPHA, OpenGL.GL_ONE_MINUS_SRC_ALPHA);
            gl.Translate(0f, 0f, -5.5f);

            // parada speletaju un dzivibas
            sp.paraaditSpeletaju(gl, SpeletajsTexture);
            paraditDzivibas();

            // ja speletajam ir dzivibas, tad tiek paraditi uzbruceji un skan muzika 
            if (Dzivibas > 0  && uzbrucejuSkaits > 0)
            {

                MediaPlayerTheme.controls.play();
                foreach (Uzbrucejs uzbrucejs in uzbrucejuSaraksts.ToList())
                {
                    uzbrucejs.paradituzbruceju(gl, UzbrucejsTexture, SimbolsTexture, uzbrucejs);
                }
                

            }
            // ja beidzas dzivibas tad attira buferus, izvada rezultatus un beidz skanet muuzika 
            if (Dzivibas == 0 )
            {
                gl.Clear(OpenGL.GL_COLOR_BUFFER_BIT | OpenGL.GL_DEPTH_BUFFER_BIT);
                MediaPlayerTheme.controls.stop();
                Dzivibas = -1;
                    
                String p = Punkti.ToString();
                String iznPret = izniciantiePretinieki.ToString();
                MessageBox.Show("Iegūtie punkti: " + p + " Iznicinatie pretinieki: " + iznPret);
            }
            if ( uzbrucejuSkaits == 0 && Dzivibas > 0)
            {
                gl.Clear(OpenGL.GL_COLOR_BUFFER_BIT | OpenGL.GL_DEPTH_BUFFER_BIT);
                MediaPlayerTheme.controls.stop();
                uzbrucejuSkaits = -1;
                String p = Punkti.ToString();
                String iznPret = izniciantiePretinieki.ToString();
                MessageBox.Show("Iegūtie punkti: " + p + " Iznicinatie pretinieki: " + iznPret);
                    
                
            }

            // izvada uzvaretu speli, ja visi uzbruceji ir iznicinati
            if (uzbrucejuSkaits < 0)
            {            
                paraditBeigas(UzvaretsTexture);                                  
            }      
                
            // izvada zaudetu speli, kad vairs nav dzivibu speletajam
            if (Dzivibas < 0)
            {
                paraditBeigas(ZaudetsTexture);
            }         
        }

        // izveido speletaja dzivibas kaa tekstuuras
        public void paraditDzivibas()
        {

            DzivibasTexture.Bind(gl);
            gl.Begin(OpenGL.GL_QUADS);

            gl.Color(1f, 1f, 1f);


            for (int i = 0; i < Dzivibas; i++)
            {
                gl.TexCoord(1.0f, 1.0f); gl.Vertex(X_dzivibas + Y_dzivibas * 0.125f * i, Y_dzivibas, -0f);
                gl.TexCoord(0.0f, 1.0f); gl.Vertex(X_dzivibas - 0.25f + Y_dzivibas * 0.125f * i, Y_dzivibas, -0f);
                gl.TexCoord(0.0f, 0.0f); gl.Vertex(X_dzivibas - 0.25f + Y_dzivibas * 0.125f * i, Y_dzivibas + 0.25f, -0f);
                gl.TexCoord(1.0f, 0.0f); gl.Vertex(X_dzivibas + Y_dzivibas * 0.125f * i, Y_dzivibas + 0.25f, -0f);

            }
            gl.End();
        }


        // izveido speles beigas kaa tekstuuru
        public void paraditBeigas(Texture tex)
        {
            tex.Bind(gl);
            gl.Begin(OpenGL.GL_QUADS);
            gl.Color(1f, 1f, 1f);

            gl.TexCoord(1.0f, 0.0f); gl.Vertex(5f, 3f, 0f);
            gl.TexCoord(1.0f, 1.0f); gl.Vertex(5f, -3f, 0f);
            gl.TexCoord(0.0f, 1.0f); gl.Vertex(-5f, -3f, 0f);
            gl.TexCoord(0.0f, 0.0f); gl.Vertex(-5f, 3f, 0f);

            gl.End();
        }

        // izveido un parada jaunu uzbruceju ik pec 1 sekundes
        private void timer1_Tick(object sender, EventArgs e)
        {
             Uzbrucejs.izveidotUzbruceju();
     
        }

        // nonem dzeltenas aizsardzibas, kad nospiedz dzelteno pogu
        private void Yellow_button_Click(object sender, EventArgs e)
        {
            foreach (Uzbrucejs uzbrucejs in uzbrucejuSaraksts.ToList())
            {

                uzbrucejs.nonemtAizsardzibuDzeltens();
            }
        }

        // nonem zilaas aizsardzibas, kad nospiedz zilo pogu
        private void Blue_button_Click(object sender, EventArgs e)
        {
         
            foreach (Uzbrucejs uzbrucejs in uzbrucejuSaraksts.ToList())
            {

                uzbrucejs.nonemtAizsardzibuZils();
            }
            
        }

        // nonem zalaas aizsardzibas, kad nospiedz zalo pogu
        private void Green_button_Click(object sender, EventArgs e)
        {
            foreach (Uzbrucejs uzbrucejs in uzbrucejuSaraksts.ToList())
            {

                uzbrucejs.nonemtAizsardzibuZals();
            }
        }

        // nonem sarkanaas aizsardzibas, kad nospiedz sarkano pogu
        private void Red_button_Click(object sender, EventArgs e)
        {
            foreach (Uzbrucejs uzbrucejs in uzbrucejuSaraksts.ToList())
            {

                uzbrucejs.nonemtAizsardzibuSarkans();
            }
        }

        public static int getdzivibas()
        {
            return Dzivibas;
        }

        public static void setDzivibas(int dzivibas)
        {
            Dzivibas = dzivibas;
        }

        public static int getPunkti()
        {
            return Punkti;
        }

        public static void setPunkti(int punkti)
        {
            Punkti = punkti;
        }
        public static int getIznicinatiePretinieki()
        {
            return izniciantiePretinieki;
        }

        public static void setIznicinatiePretinieki(int pretinieki)
        {
            izniciantiePretinieki = pretinieki;
        }

        public static int getUzbrucejuSkaits()
        {
            return uzbrucejuSkaits;
        }
        public static void setUzbrucejuSkaits(int uzbrSk)
        {
            uzbrucejuSkaits = uzbrSk;
        }


    }
}
