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

        foreach (JogoSalvo save in saves)
        {
            save.Validar();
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
