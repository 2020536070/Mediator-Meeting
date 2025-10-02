namespace MP08b__Meetings_with_forms_
{
    public interface IMediator
    {
        void Add(CfrmStaffMember staff);
        void HandleMessage(CfrmStaffMember sender, string msg);
    } //IMediator
}