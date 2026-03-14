using System;
using System.Collections.Generic;

namespace AssetManagementSystem.Models;

public partial class Vendor
{
    public int YdId { get; set; }

    public string YdName { get; set; } = null!;

    public string YdType { get; set; } = null!;

    public int YdAtypeId { get; set; }

    public DateOnly YdFromDate { get; set; }

    public DateOnly YdToDate { get; set; }

    public string YdAddr { get; set; } = null!;

    public virtual ICollection<AssetMaster> AssetMasters { get; set; } = new List<AssetMaster>();

    public virtual ICollection<PurchaseOrder> PurchaseOrders { get; set; } = new List<PurchaseOrder>();

    public virtual AssetType YdAtype { get; set; } = null!;
}
