using System.Text.Json;

internal static class SaveManager
{
    private static readonly JsonSerializerOptions OpcoesJson = new()
    {
        WriteIndented = true
    };

    public static string CaminhoFicheiro { get; } =
        Path.Combine(Environment.CurrentDirectory, "saves.json");

    public static List<JogoSalvo> Carregar()
    {
        if (!File.Exists(CaminhoFicheiro))
        {
            return new List<JogoSalvo>();
        }

        string json = File.ReadAllText(CaminhoFicheiro);
        List<JogoSalvo>? saves = JsonSerializer.Deserialize<List<JogoSalvo>>(json);

        if (saves == null || saves.Any(save => save == null))
        {
            throw new InvalidDataException("O ficheiro de saves não contém uma lista válida.");
        }

        return saves;
    }

    public static void Guardar(JogoSalvo novoSave)
    {
        List<JogoSalvo> saves = Carregar();
        saves.Insert(0, novoSave);

        string json = JsonSerializer.Serialize(saves, OpcoesJson);
        File.WriteAllText(CaminhoFicheiro, json);
    }
}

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

    public Tamagotchi RestaurarTamagotchi()
    {
        if (string.IsNullOrWhiteSpace(NomeTamagotchi) || string.IsNullOrWhiteSpace(Especie))
        {
            throw new InvalidDataException("O ficheiro de save não contém os dados do Tamagotchi.");
        }

        var tamagotchi = new Tamagotchi(NomeTamagotchi, Especie);
        tamagotchi.RestaurarEstado(Fome, Felicidade, Energia);
        return tamagotchi;
    }
}
