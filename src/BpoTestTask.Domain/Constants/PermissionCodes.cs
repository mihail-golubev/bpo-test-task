namespace BpoTestTask.Domain.Constants;

public static class PermissionCodes
{
    public const string UsersCreate = "Users.Create";
    public const string UsersRead = "Users.Read";
    public const string UsersUpdate = "Users.Update";
    public const string UsersDelete = "Users.Delete";

    public const string ProductsCreate = "Products.Create";
    public const string ProductsRead = "Products.Read";
    public const string ProductsUpdate = "Products.Update";
    public const string ProductsDelete = "Products.Delete";

    public const string OrdersCreate = "Orders.Create";
    public const string OrdersRead = "Orders.Read";
    public const string OrdersCancel = "Orders.Cancel";

    public static readonly IReadOnlyList<string> All =
    [
        UsersCreate, UsersRead, UsersUpdate, UsersDelete,
        ProductsCreate, ProductsRead, ProductsUpdate, ProductsDelete,
        OrdersCreate, OrdersRead, OrdersCancel
    ];

    public static readonly IReadOnlyList<string> DefaultCustomer =
    [
        ProductsRead,
        OrdersCreate,
        OrdersRead,
        OrdersCancel
    ];

    public static readonly IReadOnlyList<string> DefaultAdmin = All;

    public static readonly IReadOnlyList<string> AssignableToCustomer =
    [
        ProductsRead,
        OrdersCreate,
        OrdersRead,
        OrdersCancel
    ];
}
