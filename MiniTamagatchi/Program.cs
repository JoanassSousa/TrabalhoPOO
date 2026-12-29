using System.Text.Json;

Console.OutputEncoding = System.Text.Encoding.UTF8; //para aceitar caracteres esquesitos
Console.WriteLine("Bem vindo ao Mini Tamagotchi!");

// Guarda o pet e o nome do jogador durante esta sessão
Tamagotchi? tamagotchi = null;
string nomeJogador = "";

// Mostra o menu inicial até ser criado um novo pet
while (tamagotchi == null)
{
    Console.WriteLine("Escolhe uma opção:");
    Console.WriteLine("1. Continuar jogo");
    Console.WriteLine("2. Iniciar novo jogo");

    //verificar se escolha é valida
    if (!int.TryParse(Console.ReadLine(), out int opcaoInicial))
    {
        Console.WriteLine("Escolha inválida.");
        continue;
    }

    switch (opcaoInicial)
    {
        case 1:
            List<JogoSalvo> saves;
            try
            {
                saves = SaveManager.Carregar();
            }
            catch (Exception erro) when (
                erro is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
            {
                Console.WriteLine($"Não foi possível carregar os saves: {erro.Message}");
                break;
            }

            if (saves.Count == 0)
            {
                Console.WriteLine("Ainda não existem versões salvas.");
                Console.WriteLine("1. Voltar atrás");

                while (!int.TryParse(Console.ReadLine(), out int opcaoVoltar) || opcaoVoltar != 1)
                {
                    Console.WriteLine("Escolha inválida. Escreve 1 para voltar atrás.");
                }

                break;
            }

            bool escolherSave = true;
            while (escolherSave)
            {
                Console.WriteLine("Versões salvas (da mais recente para a mais antiga):");
                for (int i = 0; i < saves.Count; i++)
                {
                    JogoSalvo save = saves[i];
                    Console.WriteLine(
                        $"{i + 1}. {save.NomeTamagotchi} ({save.Especie}) - {save.DataSalvamento:dd/MM/yyyy HH:mm}");
                }

                Console.WriteLine($"{saves.Count + 1}. Voltar atrás");
                if (!int.TryParse(Console.ReadLine(), out int opcaoSave))
                {
                    Console.WriteLine("Escolha inválida.");
                    continue;
                }

                if (opcaoSave == saves.Count + 1)
                {
                    escolherSave = false;
                    continue;
                }

                if (opcaoSave < 1 || opcaoSave > saves.Count)
                {
                    Console.WriteLine("Escolha inválida.");
                    continue;
                }

                try
                {
                    JogoSalvo saveEscolhido = saves[opcaoSave - 1];
                    tamagotchi = saveEscolhido.RestaurarTamagotchi();
                    nomeJogador = saveEscolhido.NomeJogador;
                    escolherSave = false;
                }
                catch (InvalidDataException erro)
                {
                    Console.WriteLine($"Não foi possível carregar esta versão: {erro.Message}");
                    escolherSave = false;
                }
            }

            break;
        case 2://novo jogo
            Console.WriteLine("Escreve o teu nome:");
            nomeJogador = Console.ReadLine() ?? "";
            while (string.IsNullOrWhiteSpace(nomeJogador))
            {
                Console.WriteLine("O nome do jogador não pode ficar vazio.");
                Console.WriteLine("Escreve o teu nome:");
                nomeJogador = Console.ReadLine() ?? "";
            }

            if (!Console.IsOutputRedirected)
            {
                Console.Clear();
            }
            Console.WriteLine($"Olá, {nomeJogador}!");

            string? especie = null;
            while (especie == null)
            {
                Console.WriteLine("Escolhe uma espécie para o teu Tamagotchi:");
                Console.WriteLine("Gato, Cachorro, Coelho, Pinguim ou Hamster");
                string? escolhaEspecie = Console.ReadLine()?.Trim().ToLowerInvariant();
                especie = escolhaEspecie switch
                {
                    "gato" => "Gato",
                    "cachorro" => "Cachorro",
                    "coelho" => "Coelho",
                    "pinguim" => "Pinguim",
                    "hamster" => "Hamster",
                    _ => null
                };

                if (especie == null)
                {
                    Console.WriteLine("Espécie inválida. Escolhe uma das opções apresentadas.");
                }
            }

            Console.WriteLine("Escolhe um nome para o teu pet:");
            string nomeTamagotchi = Console.ReadLine() ?? "";

            // Pede novamente o nome enquanto estiver vazio ou só tiver espaços
            while (string.IsNullOrWhiteSpace(nomeTamagotchi))
            {
                Console.WriteLine("O nome do pet não pode ficar vazio.");
                Console.WriteLine("Escolhe um nome para o teu pet:");
                nomeTamagotchi = Console.ReadLine() ?? "";
            }

            tamagotchi = new Tamagotchi(nomeTamagotchi, especie);
            break;
        default:
            Console.WriteLine("Escolha inválida.");
            break;
    }
}

// Mantém o jogo aberto até o jogador escolher sair
bool continuar = true;
string? mensagemAcao = null;

while (continuar)
{
    // Apresenta o pet e os estados atuais antes de abrir o menu de ações.
    if (!Console.IsOutputRedirected)
    {
        Console.Clear();
    }

    if (mensagemAcao != null)
    {
        Console.WriteLine(mensagemAcao);
        mensagemAcao = null;
    }
    else
    {
        Console.WriteLine($"Olá, {nomeJogador}!");
        Console.WriteLine($"Este é {tamagotchi.Nome}, um {tamagotchi.Especie}.");
    }

    tamagotchi.MostrarStatus();
    Console.WriteLine($"4 - Ver menu de {tamagotchi.Nome}");

    // Aguarda a escolha para entrar no menu do pet
    while (true)
    {
        if (int.TryParse(Console.ReadLine(), out int opcaoPet) && opcaoPet == 4)
        {
            break;
        }

        Console.WriteLine("Escreve 4 para ver o menu do teu pet.");
    }

    if (!Console.IsOutputRedirected)
    {
        Console.Clear();
    }

    bool voltarAtras = false;

    // O menu de ações permanece aberto até voltar ao ecrã do pet ou sair
    while (continuar && !voltarAtras)
    {
        Console.WriteLine();
        Console.WriteLine($"Menu de ações para {tamagotchi.Nome}:");
        Console.WriteLine("1. Alimentar");
        Console.WriteLine("2. Brincar");
        Console.WriteLine("3. Dormir");
        Console.WriteLine("4. Guardar jogo");
        Console.WriteLine("5. Voltar atrás");
        Console.WriteLine("6. Sair");

        if (!int.TryParse(Console.ReadLine(), out int opcao))
        {
            Console.WriteLine(tamagotchi.Energia == 0
                ? $"{tamagotchi.Nome} está sem energia."
                : "Escolha inválida.");
            continue;
        }

        if (opcao == 1 && tamagotchi.Fome == 0)
        {
            Console.WriteLine($"{tamagotchi.Nome} está sem fome e não pode comer.");
            continue;
        }

        if (opcao == 2 && tamagotchi.Fome >= 70)
        {
            Console.WriteLine($"{tamagotchi.Nome} está com muita fome e não pode brincar.");
            continue;
        }

        if (opcao == 3 && tamagotchi.Energia == 100)
        {
            Console.WriteLine($"{tamagotchi.Nome} não tem sono e não pode dormir.");
            continue;
        }

        if (opcao == 3 && tamagotchi.Fome >= 70)
        {
            Console.WriteLine($"{tamagotchi.Nome} está com muita fome e não pode dormir.");
            continue;
        }

        // Impede alimentar ou brincar quando o pet está sem energia
        if (tamagotchi.Energia == 0 && (opcao == 1 || opcao == 2))
        {
            Console.WriteLine($"{tamagotchi.Nome} está sem energia.");
            continue;
        }

        // Executa a ação escolhida pelo jogador
        switch (opcao)
        {
            case 1:
                if (!Console.IsOutputRedirected)
                {
                    Console.Clear();
                }

                Console.WriteLine($"Escolhe um alimento para {tamagotchi.Nome}:");
                Console.WriteLine("1. Pão");
                Console.WriteLine("2. Fruta");
                Console.WriteLine("3. Carne");
                Console.WriteLine("4. Cancelar / voltar atrás");

                if (!int.TryParse(Console.ReadLine(), out int alimentoEscolhido))
                {
                    Console.WriteLine("Escolha inválida.");
                    break;
                }

                if (alimentoEscolhido == 4)
                {
                    if (!Console.IsOutputRedirected)
                    {
                        Console.Clear();
                    }

                    break;
                }

                if (alimentoEscolhido is < 1 or > 3)
                {
                    Console.WriteLine("Escolha inválida.");
                    break;
                }

                mensagemAcao = tamagotchi.Alimentar(alimentoEscolhido);
                voltarAtras = true;
                break;
            case 2:
                mensagemAcao = tamagotchi.Brincar();
                voltarAtras = true;
                break;
            case 3:
                mensagemAcao = tamagotchi.Dormir();
                voltarAtras = true;
                break;
            case 4:
                try
                {
                    SaveManager.Guardar(JogoSalvo.Criar(nomeJogador, tamagotchi));
                    mensagemAcao = $"Jogo guardado em: {SaveManager.CaminhoFicheiro}";
                    voltarAtras = true;
                }
                catch (Exception erro) when (
                    erro is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
                {
                    Console.WriteLine($"Não foi possível guardar o jogo: {erro.Message}");
                }

                break;
            case 5:
                voltarAtras = true;
                break;
            case 6:
                continuar = false;
                Console.WriteLine("Até à próxima!");
                break;
            default:
                Console.WriteLine("Escolha inválida.");
                break;
        }
    }
}
