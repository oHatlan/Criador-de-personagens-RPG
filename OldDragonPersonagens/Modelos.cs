public class Atributo
{
    public Atributo(string nome, int valor)
    {
        Nome = nome;
        Valor = valor;
    }

    public string Nome { get; }
    public int Valor { get; }

    public int Modificador
    {
        get
        {
            if (Valor <= 3) return -3;
            if (Valor <= 5) return -2;
            if (Valor <= 8) return -1;
            if (Valor <= 12) return 0;
            if (Valor <= 14) return 1;
            if (Valor <= 16) return 2;
            return 3;
        }
    }

    public override string ToString()
    {
        var sinal = Modificador >= 0 ? "+" : "";
        return $"{Nome}: {Valor} (modificador {sinal}{Modificador})";
    }
}

public class ClassePersonagem
{
    public ClassePersonagem(string nome, int pontosVidaInicial, string descricao)
    {
        Nome = nome;
        PontosVidaInicial = pontosVidaInicial;
        Descricao = descricao;
    }

    public string Nome { get; }
    public int PontosVidaInicial { get; }
    public string Descricao { get; }
}

public class Personagem
{
    public Personagem(string nome, ClassePersonagem classe, List<Atributo> atributos)
    {
        Nome = nome;
        Classe = classe;
        Atributos = atributos;
    }

    public string Nome { get; }
    public ClassePersonagem Classe { get; }
    public List<Atributo> Atributos { get; }

    public Atributo Constituicao
    {
        get
        {
            return Atributos.First(a => a.Nome == "Constituicao");
        }
    }

    public int PontosVida
    {
        get
        {
            return Classe.PontosVidaInicial + Constituicao.Modificador;
        }
    }

    public override string ToString()
    {
        var sinal = Constituicao.Modificador >= 0 ? "+" : "";
        var texto = $"Nome: {Nome}\n";
        texto += $"Classe: {Classe.Nome}\n";
        texto += $"Pontos de vida: {PontosVida}\n";
        texto += $"Calculo dos PV: {Classe.PontosVidaInicial} PV inicial da classe {sinal}{Constituicao.Modificador} modificador de Constituicao = {PontosVida}\n";
        texto += $"Constituicao usada no calculo: {Constituicao.Valor} (modificador {sinal}{Constituicao.Modificador})\n";
        texto += "Atributos:\n";

        foreach (var atributo in Atributos)
        {
            texto += $"- {atributo}\n";
        }

        return texto;
    }
}
