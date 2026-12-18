import { EntityDialog, type LazyLoadInclude } from "@serenity-is/corelib";
import { WorkOrderForm, WorkOrderRow, WorkOrderService } from "../../ServerTypes/Maintenance";

export class WorkOrderDialog extends EntityDialog<WorkOrderRow, any> implements LazyLoadInclude {
    static override [Symbol.typeInfo] = this.registerClass("MaintenanceTutorial.Maintenance.");

    protected override getFormKey() { return WorkOrderForm.formKey; }
    protected override getRowDefinition() { return WorkOrderRow; }
    protected override getService() { return WorkOrderService.baseUrl; }

    protected form = new WorkOrderForm(this);

    protected override validateBeforeSave() {
        // a cell of the parts may still be open in its editor
        if (!this.form.PartList.getGrid().commitCurrentEdit())
            return false;
        return super.validateBeforeSave();
    }
}
