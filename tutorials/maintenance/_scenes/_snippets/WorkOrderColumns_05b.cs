namespace MaintenanceTutorial.Maintenance.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderColumns
{
    [RowSelectionColumn, PinToStart]
    public string? RowSelection { get; set; }
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight, Width(50)]
    public int? WorkOrderId { get; set; }
    [EditLink, Width(260)]
    public string? Title { get; set; }
    [Width(180), EquipmentHoverCard]
    public string? EquipmentName { get; set; }
    [SortOrder(1)]
    public DateTime? DueDate { get; set; }
    [Width(140), QuickFilter]
    public WorkOrderStatus? Status { get; set; }
    public WorkOrderPriority? Priority { get; set; }
    [Width(130), QuickFilter]
    public string? AssignedUserDisplayName { get; set; }
    public DateTime? CompletedDate { get; set; }
}
