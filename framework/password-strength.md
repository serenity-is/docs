# Password Strength

Serenity's built-in password strength validator is a feature designed to validate passwords entered by users based on custom-defined security standards. This feature plays a significant role in safeguarding your application by ensuring that all user passwords adhere to strong security criteria, thus minimizing the risk of unauthorized access.

These settings can be controlled via the `appsettings.json` file within the `Membership` section, ensuring that the management of these rules is both convenient and accessible.

The `MembershipSettings` class defines several properties with default values to establish a basic level of password strength. By modifying the values in `appsettings.json`, developers can customize these properties to align with organizational security standards or to respond to evolving threats.

Here's an example of how password rules can be configured within `appsettings.json`:

```json
"Membership": {
    "MinPasswordLength": 8,
    "RequireDigit": true,
    "RequireLowercase": true,
    "RequireNonAlphanumeric": true,
    "RequireUppercase": true,
    "SaltSize": 5
}
```

Each of the attributes within `Membership` section controls a different aspect of the password policy:

- `MinPasswordLength` sets the minimum character count for passwords. Default value is 6.
- `RequireDigit` requires at least one numeral within the password. Default value is `true`.
- `RequireLowercase` and `RequireUppercase` requires the inclusion of case-sensitive letters. Default values are `true`.
- `RequireNonAlphanumeric` requires the inclusion of special characters, such as punctuation marks. Spaces are not considered special characters. Default value is `true`.
- `PasswordHashIterations` is the number of rounds of the password hash. Default value is 210,000. See [Password Hashing](accounts.md#password-hashing).
- `SaltSize` is the size of the salt of the older password hashes, which are only written without `AddPasswordHashing()`. Default value is 5.

Adjusting these settings in the `appsettings.json` is straightforward. Developers can change the default values depending on the level of password security that the application requires.

## Password Strength Validation on server side

The `IPasswordStrengthValidator` represents a contract for a password strength validation service. Here's the definition with comments explaining its purpose and usage:

```cs
/// <summary>
/// Abstraction to validate the password strength
/// </summary>
public interface IPasswordStrengthValidator
{

    /// <summary>
    /// Validates password strength
    /// </summary>
    /// <param name="password"></param>
    /// <exception cref="ValidationError">Throws validation error if password 
    /// does not match the expected password strength rules</exception>
    void Validate(string password);
}
```

The `Validate` method checks the provided password against a set of strength criteria. If the password fails to meet these criteria, the implementation should throw a `ValidationError` which aspects of the strength requirements have not been satisfied. This interface abstraction allows for different implementations of password validation logic that can be swapped out or updated independently from the rest of the application, adhering to the principles of modularity and separation of concerns.

The `PasswordStrengthValidator` class in `Serenity.Extensions` implements the `IPasswordStrengthValidator` interface and provides the default password strength validation logic. It uses the `MembershipSettings` class to get the password strength rules and throws a `ValidationError` if the password does not meet the criteria.

To integrate the `IPasswordStrengthValidator` with a Serenity based application, registration is required with the dependency injection container. The `Serenity.Extensions` package provides an `AddPasswordStrengthValidator()` extension that registers the default `PasswordStrengthValidator` as the `IPasswordStrengthValidator` implementation (using `TryAddSingleton`, so it won't override an existing registration):

```cs
public void ConfigureServices(IServiceCollection services)
{
    // ...
    services.AddPasswordStrengthValidator();
    // ...
}
```

This approach allows you to easily swap out the default implementation with a custom implementation, if necessary — register your own `IPasswordStrengthValidator` before calling `AddPasswordStrengthValidator()`, or use `AddSingleton` directly instead.

## Password Strength Validation on script side

The `PasswordStrengthValidation.ts` file in `Serenity.Extensions` contains the client side password strength validation logic. It exports `getPasswordStrengthRules`, which gets the rules from the server, `getPasswordRequirements`, which turns them into a list of rules, and `addPasswordStrengthValidation`, which adds the validation to a password editor. The indicator below uses the same list, so what it shows and what the form enforces can't drift apart.

The `addPasswordStrengthValidation` function takes 2 parameters:

- `editor` is the password editor to add the validation to.
- `uniqueName` is the unique name of the form that the editor is in. 

Here is an example usage:

```ts
import { addPasswordStrengthValidation } from "@serenity-is/extensions";

class ChangePasswordPanel<P = {}> extends PropertyPanel<ChangePasswordRequest, P> {

    protected getFormKey() { return ChangePasswordForm.formKey; }

    private form = new ChangePasswordForm(this.idPrefix);

    constructor(props: WidgetProps<P>) {
        super(props);

        addPasswordStrengthValidation(this.form.NewPassword, this.uniqueName);
        
        // ... other code
    }
}
```

## `PasswordStrengthRules` data script

Like the `UserDefinition` in `C#` and `UserData` in script side, the `PasswordStrengthRules` data script is used to transfer the password strength rules from the server to the client side. It is a simple data script with a single `PasswordStrengthRules` class that contains the password strength rules as properties.

Here is the definition of the `PasswordStrengthRules` object:

```ts
export interface PasswordStrengthRules {
    MinPasswordLength?: number;
    RequireDigit?: boolean;
    RequireLowercase?: boolean;
    RequireNonAlphanumeric?: boolean;
    RequireUppercase?: boolean;
}
```

To access the password strength rules from the client side, the function with name `getRemoteDataAsync` can be used like `await getRemoteDataAsync<PasswordStrengthRules>("PasswordStrengthRules")`. This function returns a promise that resolves to the password strength rules. The data script key is `PasswordStrengthRules` and it is defined on top of the `PasswordStrengthRulesDataScript` class in `Serenity.Extensions`.

When required, similar data script approach can be used to transfer custom password strength rules from server side to script side.

## Overriding the password screens and password strength rules

To override the password screens, you need to customize the password forms and panels. Serenity have `AccountPasswordActionsPageBase` which is the base class for the password actions pages. You need to override the `ModuleFolder` to point to your custom folder which contains `ChangePasswordPage.ts` and `SetPasswordPage.ts`. Don't forget when you override the `ModuleFolder` you need to copy or create own version of the `ForgotPasswordPage.ts` and `ResetPasswordPage.ts` files too.

After that, you can use similar approach like `PasswordStrengthRules` data script to transfer the password strength rules from server side to script side. You can use `PasswordStrengthRulesDataScript.cs` class as a sample for your custom data script class. You also need the user form of your template to use your custom password validations: `UserDialog.ts` of Serene. In StartSharp, the profile tab of the user management page adds the password rules with `addPasswordRules` of Pro.Extensions, from `UserManagementPage.initProfileForm`, so subclass the page and override `initProfileForm` to use your own.

## Rules and Strength While Typing

![The password rules on the change password page](img/password-strength.webp)

The change password, reset password and sign up pages, and the user dialogs, show the rules of the application under the new password before
it is submitted. Each rule gets a check mark once the password meets it, and a bar tells how hard the password is to guess. Use the same
functions for a password field of your own:

```ts
import { addPasswordStrengthIndicator, addPasswordStrengthValidation } from "@serenity-is/extensions";

addPasswordStrengthValidation(form.Password, this.uniqueName);
addPasswordStrengthIndicator(form.Password, {
    confirm: form.PasswordConfirm,
    userInputs: () => [form.Username.value, form.Email.value]
});
```

- `addPasswordStrengthValidation` enforces the rules in the form, and `addPasswordStrengthIndicator` only shows them. The server checks them
  again with `IPasswordStrengthValidator`.
- `confirm` adds a line that tells whether both passwords match.
- `userInputs` is what is easy to find out about the user, which doesn't make a password stronger.
- A password that can be left empty, e.g. of an existing user, has no indicator until something is typed. Call `update()` of the returned
  element after your code changes the password, or whether it is required.

The strength is an estimate made in the browser, from common words, names, years, keyboard rows and the like (`estimatePasswordStrength`). It
is never sent anywhere, and a weak password that meets the rules is still accepted. To refuse one, change the rules, or register an
`IPasswordStrengthValidator` of your own.
