# Material Icon Theme - Backend Architecture

A self-contained VS Code file-icon theme based on Material Icon Theme 5.40.0.
It preserves the upstream icon mappings and SVGs, and adds folder icons for
backend architecture and testing concepts.

## Install

From this directory, package the extension with VS Code's extension packager:

```powershell
npx --yes @vscode/vsce package
code --install-extension .\material-icon-theme-backend-architecture-1.2.0.vsix
```

Then select **Material Icon Theme - Backend Architecture** with
**Preferences: File Icon Theme**. VS Code allows only one active file-icon
theme, so selecting this extended theme is necessary to see the added icons.
The original Material Icon Theme remains installed and available to select.

## Included custom folder associations

The pack adds icons for `BuildingBlocks`, `Domain`, `Entities`, `ValueObjects`,
`Aggregates`, `Queries`, `Behaviors`, `DependencyInjection`, `IntegrationTests`,
and `UnitTests`, with separate open and closed folder artwork. It also maps
`User.IntegrationTests` and `User.UnitTests` to the corresponding test icons.
The backend's individual `*Module` folders reuse Material's Modules icon, its
API project folder reuses Material's API icon, and the existing misspelled
`Configrations` directory reuses the Configurations icon. Other folder names
that already have Material associations continue to use those upstream icons.

The additional backend associations reuse existing Material folder artwork:
`DTO`/`DTOs` use the class icon, `User`/`Users` use the admin icon,
`Role`/`Roles` and `Permission`/`Permissions` use the secure icon,
`Specification`/`Specifications` use the rules icon, and `Persistence` uses
the database icon. `Mapping`/`Mappings` and `Contract`/`Contracts` retain their
existing upstream Material associations.

`Result`/`Results` reuse the flow icon, and `UnitOfWork`/`UnitOfWorks` reuse
the DAL icon.

## Maintain

The upstream theme configuration and SVGs are bundled here rather than loaded
from the installed Material extension, so VS Code or Material extension updates
will not overwrite this pack. The bundled upstream assets are from Material
Icon Theme 5.40.0; see `LICENSE.txt`.

To incorporate a later Material release, copy its `icons` directory and
`dist/material-icons.json` into this extension, then reapply the custom icon
definitions and folder associations in `dist/material-icons.json`. Keep the
custom SVGs in `icons`, validate that every referenced path exists, and package
a new VSIX. The installed VSIX does not update automatically when this source
directory changes; install the newly packaged VSIX to apply maintenance changes.
