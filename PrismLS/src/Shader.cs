using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

namespace PrismLS
{
    public class Shader
    {
        public int Handle;
        public Shader(string vertexPath, string fragmentPath)
        {
            int vert = CompileShader(vertexPath, ShaderType.VertexShader);
            int frag = CompileShader(fragmentPath, ShaderType.FragmentShader);

            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, vert);
            GL.AttachShader(Handle, frag);
            LinkProgram();

            GL.DeleteShader(vert);
            GL.DeleteShader(frag);
        }

        public Shader(string computePath)
        {
            int comp = CompileShader(computePath, ShaderType.ComputeShader);

            Handle = GL.CreateProgram();
            GL.AttachShader(Handle, comp);
            LinkProgram();

            GL.DeleteShader(comp);
        }

        private int CompileShader(string path, ShaderType type)
        {
            int shader = GL.CreateShader(type);
            string source = File.ReadAllText(path);
            GL.ShaderSource(shader, source);
            GL.CompileShader(shader);

            GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetShaderInfoLog(shader);
                throw new Exception($"Error compiling {type}: {infoLog}");
            }

            return shader;
        }
        private void LinkProgram()
        {
            GL.LinkProgram(Handle);
            GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetProgramInfoLog(Handle);
                throw new Exception($"Program link error: {infoLog}");
            }
        }


        public void Use()
        {
            GL.UseProgram(Handle);
        }
        public void SetInt(string name, int value) =>
            GL.Uniform1(GL.GetUniformLocation(Handle, name), value);

        public void SetFloat(string name, float value) =>
            GL.Uniform1(GL.GetUniformLocation(Handle, name), value);

        public void SetMatrix4(string name, Matrix4 value) =>
            GL.UniformMatrix4(GL.GetUniformLocation(Handle, name), false, ref value);

        public void SetVector3(string name, Vector3 value) =>
            GL.Uniform3(GL.GetUniformLocation(Handle, name), value);

        private bool disposedValue = false;

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                GL.DeleteProgram(Handle);

                disposedValue = true;
            }
        }
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}