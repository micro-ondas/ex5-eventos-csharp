class Program
{
    private static void Main(string[] args)
    {
        var b = new Botao();
        var a = new Animacao();
        var l = new Log();
        var s = new Som();

        b.Clicou += a.ExibirAnimacao;
        b.Clicou += s.TocarSom;
        b.Clicou += l.RegistrarClick;

        b.Pressionar();

    }
}