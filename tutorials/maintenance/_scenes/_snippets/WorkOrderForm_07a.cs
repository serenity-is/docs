namespace MaintenanceTutorial.Maintenance.Forms;

[FormScript(InferKey = true)]
[BasedOnRow(typeof(WorkOrderRow), CheckNames = true)]
public class WorkOrderForm
{
    [Tab("General")]
    public string? Title { get; set; }
    [TextAreaEditor(Rows = 3)]
    public string? Description { get; set; }
    [HalfWidth(UntilNext = true)]
    public int? EquipmentId { get; set; }
    public int? AssignedUserId { get; set; }
    public WorkOrderStatus? Status { get; set; }
    public WorkOrderPriority? Priority { get; set; }
    [DefaultValue("today")]
    public DateTime? ReportedDate { get; set; }
    public DateTime? DueDate { get; set; }
    [ResetFormWidth, WorkOrderPartsEditor]
    public List<WorkOrderPartRow>? PartList { get; set; }
}
