using OpenTK;
using OpenTK.Input;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;

namespace Tarea3;

public class Game : GameWindow
{
    private Camara camara = new Camara(0,0);
    private MouseState _lastMouseState;
    public List<Objeto> objetos = new List<Objeto>();

    public Game() : base(1000, 600, GraphicsMode.Default, "Tarea3")
    {
        
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        camara = new Camara(Width, Height);

        GL.Enable(EnableCap.DepthTest);
        GL.ClearColor(Color4.Black);

        // Monitor 
        var verticesPantalla = new List<Vertice>
        {
            new Vertice(-4,  2.5f,  0),   // frente izq arriba
            new Vertice( 4,  2.5f,  0),   // frente der arriba
            new Vertice( 4, -2.5f,  0),   // frente der abajo
            new Vertice(-4, -2.5f,  0),   // frente izq abajo
            new Vertice(-4,  2.5f, -0.3f),
            new Vertice( 4,  2.5f, -0.3f),
            new Vertice( 4, -2.5f, -0.3f),
            new Vertice(-4, -2.5f, -0.3f),
        };
        var partePantalla = Utils.CrearBloque3D(verticesPantalla, Color4.Gray);
        

        var verticesBase = new List<Vertice>
        {
            new Vertice(-1.5f, -2.5f,  0.2f),
            new Vertice( 1.5f, -2.5f,  0.2f),
            new Vertice( 1.5f, -3.4f,  0.2f),
            new Vertice(-1.5f, -3.4f,  0.2f),
            new Vertice(-1.5f, -2.5f, -0.2f),
            new Vertice( 1.5f, -2.5f, -0.2f),
            new Vertice( 1.5f, -3.4f, -0.2f),
            new Vertice(-1.5f, -3.4f, -0.2f),
        };
        var parteBase = Utils.CrearBloque3D(verticesBase, Color4.DarkGray);
        var objetoMonitor = new Objeto(new List<Parte> { partePantalla, parteBase }, new Vertice(-3, 0, 0));
        objetos.Add(objetoMonitor);

        // 2da pantalla
        var partePantalla2 = Utils.CrearBloque3D(verticesPantalla, Color4.WhiteSmoke);
        var objetoMonitor2 = new Objeto(new List<Parte> { partePantalla2, parteBase }, new Vertice(-11.2f, 0, 0));
        //objetos.Add(objetoMonitor2);


        // CPU
        var verticesCpu = new List<Vertice>
        {
            new Vertice(-1.5f,  3,  0.5f),
            new Vertice( 1.2f,  3,  0.5f),
            new Vertice( 1.2f, -3,  0.5f),
            new Vertice(-1.5f, -3,  0.5f),
            new Vertice(-1.5f,  3, -2f),
            new Vertice( 1.2f,  3, -2f),
            new Vertice( 1.2f, -3, -2f),
            new Vertice(-1.5f, -3, -2f),
        };
        var parteCpu = Utils.CrearBloque3D(verticesCpu, Color4.DarkGray);
        var cpu = new Objeto(new List<Parte> { parteCpu }, new Vertice(3, 0, 0));
        objetos.Add(cpu);


        // Teclado
        var verticesTeclado = new List<Vertice>
        {
            new Vertice(-4,  0.2f,  1.8f),
            new Vertice( 4,  0.2f,  1.8f),
            new Vertice( 4,  0.2f, 0f),
            new Vertice(-4,  0.2f, 0f),
            new Vertice(-4, -0.2f,  1.8f),
            new Vertice( 4, -0.2f,  1.8f),
            new Vertice( 4, -0.2f, 0f),
            new Vertice(-4, -0.2f, 0f),
        };
        var parteTeclado = Utils.CrearBloque3D(verticesTeclado, Color4.Silver);
        var teclado = new Objeto(new List<Parte> { parteTeclado }, new Vertice(-3, -3, 0.3f));
        objetos.Add(teclado);




    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
        GL.MatrixMode(MatrixMode.Projection);
        GL.LoadMatrix(ref camara.Proyeccion);
        GL.MatrixMode(MatrixMode.Modelview);
        GL.LoadMatrix(ref camara.Vista);

        foreach (var objeto in objetos)
            objeto.Dibujar();

        SwapBuffers();
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, Width, Height);
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e);
        var mouse = Mouse.GetState();
        camara.ProcesarInput(Keyboard.GetState());
        camara.ProcesarMouse(mouse, _lastMouseState, (float)e.Time);
        camara.ActualizarMatrices(Width, Height);
        _lastMouseState = mouse;
    }

}