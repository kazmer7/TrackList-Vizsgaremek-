using System;
using System.Collections.Generic;

namespace TracklistApi.Models;

public partial class AlbumStat
{
    public uint AlbumId { get; set; }

    public long ReviewCount { get; set; }

    public decimal? AverageRating { get; set; }

    public decimal? WrittenReviewCount { get; set; }
}
