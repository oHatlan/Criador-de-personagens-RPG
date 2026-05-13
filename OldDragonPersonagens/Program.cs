List<ClassePersonagem> classes =
[
    new("Guerreiro", 10, "Classe focada em combate direto. Possui mais pontos de vida e representa personagens resistentes, bons com armas, armaduras e escudos."),
    new("Clerigo", 8, "Classe ligada ao poder divino. Equilibra combate e suporte, podendo representar cura, protecao, fe e magias divinas."),
    new("Ladrao", 6, "Classe agil e esperta. Representa personagens furtivos, bons em armadilhas, exploracao, ataque surpresa e resolucao de problemas."),
    new("Mago", 4, "Classe focada em magia arcana. Tem poucos pontos de vida, mas compensa com grimorio, estudo e magias poderosas.")
];

List<IDistribuicaoAtributos> distribuicoes =
[
    new DistribuicaoClassica(),
    new DistribuicaoAventureira(),
    new DistribuicaoHeroica()
];

Console.WriteLine("CRIADOR DE PERSONAGENS - OLD DRAGON");
Console.WriteLine();

Console.WriteLine("CLASSES IMPLEMENTADAS");
foreach (var classe in classes)
{
    Console.WriteLine($"- {classe.Nome} ({classe.PontosVidaInicial} PV inicial): {classe.Descricao}");
}

Console.WriteLine();
Console.WriteLine("CRIACAO DO PERSONAGEM");

Console.Write("Nome do personagem: ");
var nome = Console.ReadLine()!;

Console.WriteLine();
Console.WriteLine("Escolha a classe:");
for (var i = 0; i < classes.Count; i++)
{
    Console.WriteLine($"{i + 1} - {classes[i].Nome}");
}

Console.Write("Opcao: ");
var opcaoClasse = int.Parse(Console.ReadLine()!);
var classeEscolhida = classes[opcaoClasse - 1];

Console.WriteLine();
Console.WriteLine("Escolha o metodo de atributos:");
for (var i = 0; i < distribuicoes.Count; i++)
{
    Console.WriteLine($"{i + 1} - {distribuicoes[i].Nome}: {distribuicoes[i].Descricao}");
}

Console.Write("Opcao: ");
var opcaoDistribuicao = int.Parse(Console.ReadLine()!);
var distribuicaoEscolhida = distribuicoes[opcaoDistribuicao - 1];

var personagem = new Personagem(
    nome,
    classeEscolhida,
    distribuicaoEscolhida.Gerar());

Console.WriteLine();
Console.WriteLine("PERSONAGEM CRIADO");
Console.WriteLine($"Metodo de atributos: {distribuicaoEscolhida.Nome}");
Console.WriteLine(personagem);
