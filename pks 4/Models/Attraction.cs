using System.ComponentModel.DataAnnotations;

namespace pks_4.Models;

public class Attraction
{
    public int Id { get; set; }

    [Required]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Краткое описание")]
    public string ShortDescription { get; set; } = string.Empty;

    [Required]
    [Display(Name = "История")]
    public string History { get; set; } = string.Empty;

    [Display(Name = "Фотография")]
    public string PhotoUrl { get; set; } = string.Empty;

    [Display(Name = "Часы работы")]
    public string OpeningHours { get; set; } = string.Empty;

    [Display(Name = "Стоимость посещения")]
    public string TicketPrice { get; set; } = string.Empty;

    public int CityId { get; set; }

    public City? City { get; set; }
}
