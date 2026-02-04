using System.ComponentModel.DataAnnotations;
namespace Demo.Classes;

public class DemoClass
{
    [Required, MinLength(2), MaxLength(5)]
    public required string ClassLibraryRequirement {get;set;}
}
