namespace Exercices.Dtos;

public class MovieDto
{
    public int Id { get; set; }
    public string Titre { get; set; } = string.Empty;
    public int Annee { get; set; }
    public double Note { get; set; }

    public int? NullableTest { get; set; }

    public string Resume() => $"Id : {Id} - {Titre} ({Annee}) - {Note}/10";
}
