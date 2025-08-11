using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace PrismLS
{
    public class VertexArray
    {
        int vao;
        bool disposed = false;
        public VertexArray()
        {
            vao = GL.GenVertexArray();
        }
        public void SetVertexAttribPointer(int index, int size, VertexAttribPointerType type, bool normalized, int stride, int offset)
        {
            Bind();
            GL.VertexAttribPointer(index, size, type, normalized, stride, offset);
            GL.EnableVertexAttribArray(index);
            Unbind();
        }
        public void Bind()
        {
            GL.BindVertexArray(vao);
        }
        public void Unbind()
        {
            GL.BindVertexArray(0);
        }
        public void Dispose()
        {
            if (!disposed)
            {
                GL.DeleteVertexArray(vao);
                disposed = true;
            }
        }
    }
}
