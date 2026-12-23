insert into UserDepartmentMapping
select usr.Id, usr.Id, usr.DepartmentId, loc.MDEnterpriseId, 1, 0, '00000000-0000-0000-0000-000000000000', GETDATE(), '00000000-0000-0000-0000-000000000000', GETDATE()
from AspNetUsers usr
left join MDLocation loc
on usr.DepartmentId = loc.Id
where usr.IsDeleted = 0 and usr.DepartmentId is not null and loc.MDEnterpriseId is not null