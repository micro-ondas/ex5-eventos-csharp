class Botao
{
    public event EventHandler Clicou;

    public void Pressionar()
    {
        Console.WriteLine("Botão pressionado!");
        Clicou?.Invoke(this, EventArgs.Empty);
    }
}