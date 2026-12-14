using SharpGL.SceneGraph.Assets;
using SharpGL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;
using System.Security.Cryptography.X509Certificates;

namespace MD1_Veinberga
{
    public  class Uzbrucejs
    {

        float X;
        float Y;
        float speedX;      
        float speedY;
        

        float izmers;
        float[] krasa;


        private int aizsardzibas = 3;

        public static float[] kraasa1 = { 1f, 0f, 0f }; //red
        public static float[] kraasa2 = { 0f, 1f, 0f }; // green
        public static float[] kraasa3 = { 0f, 0f, 1f }; // blue
        public static float[] kraasa4 = { 1f, 1f, 0f }; // yellow

        public static Array[] kraasas = { kraasa1, kraasa2, kraasa3, kraasa4 };

        public Uzbrucejs() { }

        public Uzbrucejs(float x, float y, float speed, float izmers, int aizsardzibas, float[] krasa)
        {
            X = x;
            Y = y;

            this.speedX = speed * x;
            this.speedY = speed * y;
            this.izmers = izmers;
            this.aizsardzibas = aizsardzibas;
            for (int i = 0; i < aizsardzibas; i++)
            {                
                this.krasa = krasa;                    
            }
        }
        
        // funkcija kas izveido textūru uzbrucējam
        private void uzzimetUzbruceju(OpenGL gl, Texture tex)
        {
            gl.Enable(OpenGL.GL_TEXTURE_2D);
            tex.Bind(gl);
            gl.Begin(OpenGL.GL_QUADS);
            gl.Color(1f, 1f, 1f);
            gl.TexCoord(1f, 0f); gl.Vertex(X + (izmers / 2), Y + (izmers / 2));
            gl.TexCoord(1f, 1f); gl.Vertex(X + (izmers / 2), Y - (izmers / 2));
            gl.TexCoord(0f, 1f); gl.Vertex(X - (izmers / 2), Y - (izmers / 2));
            gl.TexCoord(0f, 0f); gl.Vertex(X - (izmers / 2), Y + (izmers / 2));
            gl.End();
        }


        //funkcija, kas izveido uzbrucēju random koorninātās un pievieno sarakstā
        public static void izveidotUzbruceju()
        {
            Random rndm = new Random();
            float x;
            float y;
            float speed = 0.005f;
            float izmers = 0.25f;
            int aizsardzibas = 3;
            float[] krasa = (float[])kraasas[rndm.Next(0, 4)];
            

            y = (float)(rndm.NextDouble() * (2 + 2)) - 2;

            if (y == 2 || y == -2)
            {
                x = (float)(rndm.NextDouble() * (4 + 4)) - 4;
            }
            else
            {
                int newNumber;
                do
                {
                    newNumber = rndm.Next(-4, 5);
                } while (newNumber != 4 && newNumber != -4);

                x = newNumber;
            }

            Uzbrucejs uzbrucejs = new Uzbrucejs(x, y, speed, izmers, aizsardzibas, krasa);
            Form1.uzbrucejuSaraksts.Add(uzbrucejs);
                
             

        }

        // funkcija, kas apvieno nepieciešamo info par uzbruceju - uzzime, attēlo pārvietošanos un uzzime aizsardzibas
        public void paradituzbruceju(OpenGL gl, Texture tex1, Texture tex2, Uzbrucejs u)
        {                
            uzzimetUzbruceju(gl, tex1);
            uzbrucejaParvietosanas(u);
            aizsardziba(gl, tex2, 0.1f);
            
            if (getAizsardzibas() > 0 && (getX() < 0.1 && getX() > -0.1 && getY() < 0.1 && getY() > -0.1))
            {
                int uzbrSk = Form1.getUzbrucejuSkaits();
                Form1.setUzbrucejuSkaits(uzbrSk - 1);
            }
            
        }


        // funkcija kas nodrošina uzbruceja parvietošanos
        private void uzbrucejaParvietosanas(Uzbrucejs u)
        {
            // nonem uzbruceju, ja tas sasniedz speletaju, samazina dzivibas un samazina uzbruceju sakitu
            if (getX() < 0.1 && getX() > -0.1 && getY() < 0.1 && getY() > -0.1)
            {
                Form1.uzbrucejuSaraksts.Remove(u);
                int dz = Form1.getdzivibas();
                Form1.setDzivibas(dz - 1);

                int uzbrSk = Form1.getUzbrucejuSkaits();
                Form1.setUzbrucejuSkaits(uzbrSk - 1);

            }
            // nonem uzbruceju, ja tam beidzas aizsardzības, piekskaita punktus un iznicinatos uzbrucejus speletaja rezultatam un samazina uzbruceju skaitu
            if (getAizsardzibas() < 1)
            {
                Form1.uzbrucejuSaraksts.Remove(u);


                int p = Form1.getPunkti();
                Form1.setPunkti(p + 5);

                int iznicPret = Form1.getIznicinatiePretinieki();
                Form1.setIznicinatiePretinieki(iznicPret + 1);

                int uzbrSk = Form1.getUzbrucejuSkaits();
                Form1.setUzbrucejuSkaits(uzbrSk - 1);

            }
            // uzbrucejs parvietojas
            else
            {
                X = X - speedX;
                Y = Y - speedY;
            }          
        }

        // izveido uzbrucejam vairaakas aizsardziibas
        private void aizsardziba(OpenGL gl, Texture tex, float izmers) // vektors pos ir katra simbols[i] koordinātes (simbols[i].Position)
        {
 
            gl.Enable(OpenGL.GL_TEXTURE_2D);
            tex.Bind(gl);
            gl.Begin(OpenGL.GL_QUADS);
 

            for (int i = 0; i < aizsardzibas; i++)
                {                
                    gl.Color(getKrasa());
                    gl.TexCoord(1f, 0f); gl.Vertex(X + izmers + izmers * -i, Y + (getIzmers() / 2) + izmers);
                    gl.TexCoord(1f, 1f); gl.Vertex(X + izmers + izmers * -i, Y + (getIzmers() / 2));
                    gl.TexCoord(0f, 1f); gl.Vertex(X + izmers * -i, Y + (getIzmers() / 2));
                    gl.TexCoord(0f, 0f); gl.Vertex(X + izmers * -i, Y + (getIzmers() / 2) + izmers);
                }        
            gl.End();
        }

        // nonem aizsardzibu ja ta ir sarkana
        public void nonemtAizsardzibuSarkans()
        {           
            if(getKrasa() == kraasa1){
                int a = getAizsardzibas();
                setAizsardzibas(a - 1);

            }

        // nonem aizsardzibu ja ta ir zala
        }
        public void nonemtAizsardzibuZals()
        {
            if (getKrasa() == kraasa2)
            {
                int a = getAizsardzibas();
                setAizsardzibas(a - 1);
            }
        }

        // nonem aizsardzibu ja ta ir zila
        public void nonemtAizsardzibuZils()
        {
            if (getKrasa() == kraasa3)
            {
                int a = getAizsardzibas();
                setAizsardzibas(a - 1);
            }
        }

        // nonem aizsardzibu ja ta ir dzeltena
        public void nonemtAizsardzibuDzeltens()
        {
            if (getKrasa() == kraasa4)
            {
                int a = getAizsardzibas();
                setAizsardzibas(a - 1);
            }
        }
        public  float getX()
        {
            return X;
        }

        public  float getY()
        {
            return Y;
        }
        public float getIzmers()
        {
            return izmers;
        }
        public int getAizsardzibas()
        {
            return aizsardzibas;
        }

        public void setAizsardzibas(int a)
        {
            aizsardzibas = a;
        }
        public float[] getKrasa()
        {
            return krasa;
        }
    }
}

