internal sealed class JogoSalvo
{
    public string NomeJogador { get; set; } = "";
    public string NomeTamagotchi { get; set; } = "";
    public string Especie { get; set; } = "";
    public int Fome { get; set; }
    public int Felicidade { get; set; }
    public int Energia { get; set; }
    public DateTime DataSalvamento { get; set; }

    public static JogoSalvo Criar(string nomeJogador, Tamagotchi tamagotchi)
    {
        return new JogoSalvo
        {
            NomeJogador = nomeJogador,
            NomeTamagotchi = tamagotchi.Nome,
            Especie = tamagotchi.Especie,
            Fome = tamagotchi.Fome,
            Felicidade = tamagotchi.Felicidade,
            Energia = tamagotchi.Energia,
            DataSalvamento = DateTime.Now
        };
    }

    internal void Validar()
    {
        if (string.IsNullOrWhiteSpace(NomeJogador))
        {
            throw new InvalidDataException("O ficheiro de save não contém o nome do jogador.");
        }

        if (string.IsNullOrWhiteSpace(NomeTamagotchi) || string.IsNullOrWhiteSpace(Especie))
        {
            throw new InvalidDataException("O ficheiro de save não contém os dados do Tamagotchi.");
        }

        if (Especie.ToUpperInvariant() is not ("GATO" or "CACHORRO" or "COELHO" or "PINGUIM" or "HAMSTER"))
        {
            throw new InvalidDataException($"A espécie '{Especie}' não existe.");
        }

        var tamagotchi = new Tamagotchi(NomeTamagotchi, Especie);
        tamagotchi.RestaurarEstado(Fome, Felicidade, Energia);
    }

    public Tamagotchi RestaurarTamagotchi()
    {
        Validar();

        var tamagotchi = new Tamagotchi(NomeTamagotchi, Especie);
        tamagotchi.RestaurarEstado(Fome, Felicidade, Energia);
        return tamagotchi;
    }
}
