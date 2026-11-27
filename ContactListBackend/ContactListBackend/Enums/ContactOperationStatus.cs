namespace ContactListBackend.Enums
{
    public enum ContactOperationStatus
    {
        Success,
        NotFound,
        EmailTaken,
        CategoryNotFound,
        BusinessSubCategoryNotFound,
        BusinessSubCategoryNotAllowed,
        OtherCategoryNotAllowed,
        DateOfBirthInFuture
    }
}
