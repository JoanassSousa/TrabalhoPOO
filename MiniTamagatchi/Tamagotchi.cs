public class Tamagotchi
{
    // Os estados só podem ser alterados dentro da classe, através das ações do pet
    public string Nome { get; set; }
    public string Especie { get; }
    public int Fome { get; private set; }
    public int Felicidade { get; private set; }
    public int Energia { get; private set; }

    // Cria um pet com os três estados no valor inicial de 50
    public Tamagotchi(string nome, string especie)
    {
        Nome = nome;
        Especie = especie;
        Fome = 50;
        Felicidade = 50;
        Energia = 50;
    }

    internal void RestaurarEstado(int fome, int felicidade, int energia)
    {
        if (fome is < 0 or > 100 || felicidade is < 0 or > 100 || energia is < 0 or > 100)
        {
            throw new InvalidDataException("Os estados do Tamagotchi no ficheiro de save são inválidos.");
        }

        Fome = fome;
        Felicidade = felicidade;
        Energia = energia;
    }

    // Diminui o estado de fome conforme o alimento escolhido
    public string? Alimentar()
    {
        if (Energia == 0)
        {
            return $"{Nome} está sem energia.";
        }

        if (!Console.IsOutputRedirected)
        {
            Console.Clear();
        }

        Console.WriteLine($"Escolhe um alimento para {Nome}:");
        Console.WriteLine("1. Pão");
        Console.WriteLine("2. Fruta");
        Console.WriteLine("3. Carne");
        Console.WriteLine("4. Cancelar / voltar atrás");

        // Confirma que a escolha introduzida é um número
        if (!int.TryParse(Console.ReadLine(), out int numero))
        {
            Console.WriteLine("Escolha inválida.");
            return null;
        }

        if (numero == 4)
        {
            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }

            return null;
        }

        // Cada alimento reduz a fome numa quantidade diferente
        int reducao = numero switch
        {
            1 => 10,
            2 => 15,
            3 => 20,
            _ => 0
        };

        if (reducao == 0)
        {
            Console.WriteLine("Escolha inválida.");
            return null;
        }

        // Impede que a fome fique abaixo de 0
        Fome = Math.Max(0, Fome - reducao);

        string alimento = numero switch
        {
            1 => "pão",
            2 => "fruta",
            3 => "carne",
            _ => "comida"
        };

        return $"{Nome} comeu {alimento}!";
    }

    // Brincar aumenta a felicidade e gasta energia, mantendo os valores entre 0 e 100.
    public string Brincar()
    {
        if (Energia == 0)
        {
            return $"{Nome} está sem energia.";
        }

        Felicidade = Math.Min(100, Felicidade + 10);
        Energia = Math.Max(0, Energia - 10);

        return $"{Nome} brincou!";
    }

    public string Dormir()
    {
        Energia = 100;
        return $"{Nome} dormiu e recuperou a energia!";
    }

    public void MostrarStatus()
    {
        Console.WriteLine();

        // Desenho do pet e estados apresentados lado a lado, linha a linha
        string[] imagem = Especie.ToUpperInvariant() switch
        {
            "CACHORRO" => new[]
            {
                "╭━┳━╭━╭━╮╮",
                "┃┈┈┈┣▅╋▅┫┃",
                "┃┈┃┈╰━╰━━━━━━╮",
                "╰┳╯┈┈┈┈┈┈┈┈┈◢▉◣",
                "╲┃┈┈┈┈┈┈┈┈┈▉▉▉",
                "╲┃┈┈┈┈┈┈┈┈┈◥▉◤",
                "╲┃┈┈┈┈╭━┳━━━━╯",
                "╲┣━━━━━━┫"
            },
            "COELHO" => new[]
            {
                " ⢀⣀⠀⠀⠀⠀⠀⠀⢀⣀⠀",
                "⢠⣯⢬⣷⡀⠀⠀⣴⡯⢌⣧",
                "⠸⣿⠀⠹⣷⠀⢸⡝⠀⢸⡿",
                "⠀⠻⣧⣀⣿⣦⣼⡁⣠⣿⠃",
                "⠀⢀⡾⠋⠀⠀⠀⠈⠙⣯⠀",
                "⠀⣾⠀⠀⠀⠀⠀⠀⠀⠀⠸⡆",
                "⢰⡧⢄⢰⡆⠀⢰⡆⡠⢄⣧",
                "⠀⠳⣼⣤⣤⣤⣤⣤⣧⠾⠁"
            },
            "PINGUIM" => new[]
            {
                "   ~",
                " (o o)",
                " / V \\",
                "/( _ )\\",
                " ^^ ^^"
            },
            "HAMSTER" => new[]
            {
                "₍ᐢ·͈༝·͈ᐢ₎"
            },
            _ => new[]
            {
                "  ╱|、",
                " (˚ˎ 。7",
                "  |、˜〵",
                "  じしˍ,)ノ"
            }
        };
        string[] status =
        {
            $"Status de {Nome}:",
            $"Fome: {Fome}/100",
            $"Felicidade: {Felicidade}/100",
            $"Energia: {Energia}/100"
        };

        int larguraImagem = Math.Max(18, imagem.Max(linha => linha.Length) + 2);
        int numeroLinhas = Math.Max(imagem.Length, status.Length);

        for (int i = 0; i < numeroLinhas; i++)
        {
            string desenho = i < imagem.Length ? imagem[i] : string.Empty;
            if (i < status.Length)
            {
                Console.WriteLine(desenho.PadRight(larguraImagem) + status[i]);
            }
            else
            {
                Console.WriteLine(desenho);
            }
        }

        Console.WriteLine();
    }
}
