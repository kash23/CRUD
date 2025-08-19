using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace CRUD;

public partial class List
{
    public int Id { get; set; }

    public int Userid { get; set; }

    public string? Task { get; set; }

    public int Priority { get; set; }

    public int Status { get; set; }

    [DisplayFormat(DataFormatString = "{0:yy/MM/dd}")]
    public DateTime? Startdate { get; set; }

    [DisplayFormat(DataFormatString = "{0:yy/MM/dd}")]
    public DateTime? Enddate { get; set; }
}
