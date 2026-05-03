using System;
using System.Collections.Generic;

namespace ShoeStoryRPM16.Models;

public partial class Shoe
{
    public int Id { get; set; }

    public string Article { get; set; } = null!;

    public string Name { get; set; } = null!;

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    public string Sizes { get; set; } = null!;

    public string Factory { get; set; } = null!;

    public DateOnly DeliveryDate { get; set; }
}
