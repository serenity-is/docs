[@serenity-is/sleekgrid](../README.md) / EditorLock

# Class: EditorLock

Defined in: [src/core/editing.ts](https://github.com/serenity-is/Serenity/blob/master/packages/sleekgrid/src/core/editing.ts)

Locking helper that ensures only a single [EditController](../interfaces/EditController.md) is active at a time.
Prevents concurrent edits and validation races; the grid queries this before
navigating, sorting, or scrolling while an edit is open.

## Constructors

### Constructor

> **new EditorLock**(): `EditorLock`

#### Returns

`EditorLock`

## Methods

### activate()

> **activate**(`editController`): `void`

Acquires the edit lock for the given controller.
Throws if another controller already holds the lock or if the controller
does not implement the required methods.

#### Parameters

##### editController

[`EditController`](../interfaces/EditController.md)

Controller acquiring the lock.

#### Returns

`void`

***

### cancelCurrentEdit()

> **cancelCurrentEdit**(): `boolean`

Attempts to cancel the current edit via the active controller.

#### Returns

`boolean`

`true` if cancelled (or no edit was active).

***

### commitCurrentEdit()

> **commitCurrentEdit**(): `boolean`

Attempts to commit the current edit via the active controller.

#### Returns

`boolean`

`true` if committed (or no edit was active), `false` if validation failed.

***

### deactivate()

> **deactivate**(`editController`): `void`

Releases the edit lock held by the given controller.
Throws if the controller is not the currently active one.

#### Parameters

##### editController

[`EditController`](../interfaces/EditController.md)

Controller releasing the lock.

#### Returns

`void`

***

### isActive()

> **isActive**(`editController?`): `boolean`

Checks whether an edit controller currently holds the edit lock.

#### Parameters

##### editController?

[`EditController`](../interfaces/EditController.md)

Controller to test; when omitted, returns `true` if *any* controller is active.

#### Returns

`boolean`

Whether the given (or any) controller is active.
