using SharpGL;
using SharpGL.SceneGraph.Assets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MD1_Veinberga
{
    internal class Speletajs
    {
        float X;
        float Y;

        float izmers = 0.5f;

        public Speletajs() { }

        public Speletajs(float x, float y, float izmers)
        {
            this.X = x;
            this.Y = y;
            this.izmers = izmers;
        }


        // funkcija kas izveido speletaja teksturu
        public void paraaditSpeletaju(OpenGL gl, Texture tex)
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


    }
}
