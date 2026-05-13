public interface IDistribuicaoAtributos
{
    string Nome { get; }
    string Descricao { get; }
    List<Atributo> Gerar();
}

public abstract class DistribuicaoBase : IDistribuicaoAtributos
{
    private readonly Random _random = new();
    private readonly string[] _nomes = ["Forca", "Destreza", "Constituicao", "Inteligencia", "Sabedoria", "Carisma"];

    public abstract string Nome { get; }
    public abstract string Descricao { get; }
    public abstract List<Atributo> Gerar();

    protected int RolarD6()
    {
        return _random.Next(1, 7);
    }

    protected int Rolar3D6()
    {
        return RolarD6() + RolarD6() + RolarD6();
    }

    protected int Rolar4D6DescartandoMenor()
    {
        var dados = new List<int> { RolarD6(), RolarD6(), RolarD6(), RolarD6() };
        dados.Sort();
        dados.RemoveAt(0);
        return dados.Sum();
    }

    protected List<Atributo> CriarAtributos(List<int> valores)
    {
        var atributos = new List<Atributo>();

        for (var i = 0; i < _nomes.Length; i++)
        {
            atributos.Add(new Atributo(_nomes[i], valores[i]));
        }

        return atributos;
    }

    protected List<Atributo> CriarAtributosComEscolha(List<int> valores)
    {
        var atributos = new List<Atributo>();

        foreach (var nome in _nomes)
        {
            Console.WriteLine();
            Console.WriteLine($"Escolha o valor para {nome}:");

            for (var i = 0; i < valores.Count; i++)
            {
                Console.WriteLine($"{i + 1} - {valores[i]}");
            }

            Console.Write("Opcao: ");
            var opcao = int.Parse(Console.ReadLine()!);
            var valorEscolhido = valores[opcao - 1];

            atributos.Add(new Atributo(nome, valorEscolhido));
            valores.RemoveAt(opcao - 1);
        }

        return atributos;
    }
}

public class DistribuicaoClassica : DistribuicaoBase
{
    public override string Nome => "Classica";
    public override string Descricao => "Rola 3d6 para cada atributo e coloca os valores em ordem. E a opcao mais aleatoria e voce nao escolhe onde cada valor entra.";

    public override List<Atributo> Gerar()
    {
        var valores = new List<int>();

        for (var i = 0; i < 6; i++)
        {
            valores.Add(Rolar3D6());
        }

        return CriarAtributos(valores);
    }
}

public class DistribuicaoAventureira : DistribuicaoBase
{
    public override string Nome => "Aventureira";
    public override string Descricao => "Rola 3d6 seis vezes. Depois voce escolhe onde colocar cada valor, permitindo montar melhor o personagem.";

    public override List<Atributo> Gerar()
    {
        var valores = new List<int>();

        for (var i = 0; i < 6; i++)
        {
            valores.Add(Rolar3D6());
        }

        return CriarAtributosComEscolha(valores);
    }
}

public class DistribuicaoHeroica : DistribuicaoBase
{
    public override string Nome => "Heroica";
    public override string Descricao => "Rola 4d6 seis vezes, descarta o menor dado de cada rolagem e depois voce escolhe onde colocar os valores. Costuma gerar personagens mais fortes.";

    public override List<Atributo> Gerar()
    {
        var valores = new List<int>();

        for (var i = 0; i < 6; i++)
        {
            valores.Add(Rolar4D6DescartandoMenor());
        }

        return CriarAtributosComEscolha(valores);
    }
}


