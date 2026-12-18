namespace MaintenanceTutorial.Maintenance.Columns;

[ColumnsScript(InferKey = true)]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderColumns
{
    [EditLink, DisplayText(TextKey = "Db.Shared.RecordId"), AlignRight, Width(50)]
    public int? WorkOrderId { get; set; }
    [EditLink, Width(260)]
    public string? Title { get; set; }
    [Width(180)]
    public string? EquipmentName { get; set; }
    [SortOrder(1)]
    public DateTime? DueDate { get; set; }
    [Width(140)]
    public WorkOrderStatus? Status { get; set; }
    public WorkOrderPriority? Priority { get; set; }
    [Width(130)]
    public string? AssignedUserDisplayName { get; set; }
    public DateTime? CompletedDate { get; set; }
}
