namespace AgenciaTurismoParte1.Services;

public class RegistroOperacoes
{
    private readonly string _caminho;
    private readonly object _controle = new();
    private readonly List<string> _mensagens = [];
    // Parte 1.2: cada método associado recebe a mesma mensagem e não devolve valor.
    private readonly Action<string> _registrar;

    public RegistroOperacoes(IWebHostEnvironment ambiente)
    {
        _caminho = Path.Combine(ambiente.ContentRootPath, "App_Data", "reservas.log");
        // A primeira atribuição inicia a lista; cada += acrescenta outro destino na ordem de execução.
        _registrar = LogToConsole;
        _registrar += LogToFile;
        _registrar += LogToMemory;
    }

    // Uma única invocação executa os três métodos associados.
    public void Registrar(string mensagem) => _registrar(mensagem);

    public IReadOnlyList<string> ConsultarMemoria()
    {
        lock (_controle)
        {
            // Entrega à página uma cópia da lista para que ela possa ler enquanto chegam novos registros.
            return _mensagens.ToArray();
        }
    }

    // Também é o método inscrito no evento de lotação da Parte 1.4.
    public void LogToConsole(string mensagem) => Console.WriteLine(mensagem);

    // Acrescenta a mensagem a App_Data/reservas.log. O bloqueio evita escritas simultâneas pelo serviço.
    private void LogToFile(string mensagem)
    {
        lock (_controle)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_caminho)!);
                File.AppendAllLines(_caminho, [mensagem]);
            }
            catch (IOException erro)
            {
                Console.Error.WriteLine($"Falha ao gravar log: {erro.Message}");
            }
            catch (UnauthorizedAccessException erro)
            {
                Console.Error.WriteLine($"Falha ao gravar log: {erro.Message}");
            }
        }
    }

    // Mantém a mensagem disponível para a página de demonstração durante esta execução.
    private void LogToMemory(string mensagem)
    {
        lock (_controle)
        {
            _mensagens.Add(mensagem);
        }
    }
}
