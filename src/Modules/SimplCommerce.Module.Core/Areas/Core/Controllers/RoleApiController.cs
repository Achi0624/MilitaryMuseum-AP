using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using SimplCommerce.Infrastructure.Data;
using SimplCommerce.Module.Core.Areas.Core.ViewModels;
using SimplCommerce.Module.Core.Extensions;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Core.Services;

namespace SimplCommerce.Module.Core.Areas.Core.Controllers
{
    [Area("Core")]
    [Route("api/roles")]
    public class RoleApiController : Controller
    {
        private readonly IApiLogService _apiLogServiceRepository;
        private readonly IWorkContext _workContext;
        private readonly IRepository<Role> _roleRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Function> _funRepository; 
        private readonly IRepository<Privilege> _privilegeRepository;   
        private readonly IRepository<FunctionDetail> _functionDetailRepository;
        private readonly IRepository<PrivilegeDetail> _privilegeDetailRepository;
        private readonly IRolePrivilegeService _service;

        public RoleApiController(
            IApiLogService apiLogServiceRepository,
            IWorkContext workContext,
            IRepository<Role> roleRepository, 
            IRepository<Function> funRepository, 
            IRepository<Privilege> privilegeRepository,
            IRolePrivilegeService service, 
            IRepository<FunctionDetail> functionDetailRepository, 
            IRepository<PrivilegeDetail> privilegeDetailRepository,
            IRepository<User> userRepository)
        {
            _apiLogServiceRepository = apiLogServiceRepository;
            _workContext = workContext;
            _roleRepository = roleRepository;
            _funRepository = funRepository;
            _privilegeRepository = privilegeRepository;
            _service = service;
            _functionDetailRepository = functionDetailRepository;
            _privilegeDetailRepository = privilegeDetailRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var roles = await _roleRepository.Query().Select(x => new
            {
                x.Id,
                x.Name,
                x.NormalizedName,
            }).ToListAsync();

            return Json(roles);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromBody] RoleForm form)
        {
            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>
            {
                { "ID", form.id },
                { "Name", form.name }
            };

            //系統操作紀錄
            SystemOperationLog sol = new SystemOperationLog
            {
                SystemType = 2,
                UserId = currentUser.Id,
                FunctionId = FunctionConstants.ROLES,
                OperationTable = DataBaseConstants.CORE_ROLE,
                OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                OperationDataCount = 1,
                UserIp = userIp,
                OperationTime = now
            };


            var success = true;
            var message = "";
            if (string.IsNullOrEmpty(form.name))
            {
                message += "請輸入角色代碼\n";
            }
            if (string.IsNullOrEmpty(form.normalizedName))
            {
                message += "請輸入角色名稱\n";
            }
            if (string.IsNullOrEmpty(message))
            {
                message = "更新成功";
                if (form.id != null)
                {
                    var role = await _roleRepository.Query().FirstOrDefaultAsync(x => x.Id == form.id);
                    if (role == null)
                    {
                        success = false;
                        message = string.Format("更新失敗，查詢不到ID{0}資料", form.id);
                    }
                    else
                    {
                        if (role.NormalizedName != form.normalizedName)
                        {
                            beforeData.Add("NormalizedName", role.NormalizedName);
                            afterData.Add("NormalizedName", form.normalizedName);
                            role.NormalizedName = form.normalizedName;
                            await _service.UpdateRoleAsync(role);

                            sol.OperationType = OperationType.MODIFY;
                            sol.OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });
                            sol.OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore });

                            _apiLogServiceRepository.AddOperationLog(sol);
                        }
                        
                    }
                    
                }
                else
                {
                    message = "新增成功";
                    var role = new Role { 
                        Name = form.name,
                        NormalizedName = form.normalizedName
                    };
                    await _service.AddRoleAsync(role);

                    sol.OperationType = OperationType.ADD;
                    _apiLogServiceRepository.AddOperationLog(sol);
                }
            }
            Dictionary<string, object> res = new Dictionary<string, object>();
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }

        [HttpPost("queryPrivilege/{id}")]
        public async Task<IActionResult> QueryPrivilege(long id)
        {
            var role = await _roleRepository.Query().FirstOrDefaultAsync(x=>x.Id == id);
            var privileges = await _privilegeRepository.Query().Where(x=>x.RoleId == id).ToListAsync();
            var functions = await _funRepository.Query().Where(x=>x.IsVisble == true).OrderBy(x=> x.ModuleNumber).ThenBy(x=>x.FunctionNumber) .ToListAsync();
            if (functions == null)
            {
                return NotFound();
            }
            var list = new List<PrivilegeData>();
            if(privileges == null || privileges.Count == 0)
            {   
                foreach( var fun in functions) {
                    list.Add(new PrivilegeData
                    {
                        FuncitonId = fun.Id,
                        FunctionUrl = fun.FunctionUrl,
                        ModuleName = fun.ModuleName,
                        FunctionName = fun.FunctionName,
                    });
                }
            }
            else
            {
                foreach (var fun in functions)
                {
                    bool isVisble = false;
                    foreach(var privilege in privileges)
                    {
                        if (privilege.FunctionId == fun.Id)
                        {
                            isVisble = true;
                            break;
                        }
                    }
                    list.Add(new PrivilegeData
                    {
                        FuncitonId = fun.Id,
                        FunctionUrl = fun.FunctionUrl,
                        ModuleName = fun.ModuleName,
                        FunctionName = fun.FunctionName,
                        IsVisble = isVisble
                    });
                }
            }
            var res = new PrivilegeVm
            {
                Name = role.Name,
                NormalizedName = role.NormalizedName,
                PrivilegeList = list
            };
            return Json(res) ;
        }

        [HttpPut("editRolePrivilege")]
        public async Task<IActionResult> EditRolePrivilege([FromBody] RolePrivilegeForm form)
        {
            var success = true;
            var message = "更新成功";

            //系統操作紀錄所需變數
            var currentUser = await _workContext.GetCurrentUser(); //取得使用者的資料
            string userIp = _workContext.GetUserIp(); //取得使用者的IP
            DateTime now = DateTime.Now;
            var beforeData = new Dictionary<string, object>();
            var afterData = new Dictionary<string, object>();
            var operationData = new Dictionary<string, object>();
            operationData.Add("RoleId", form.Id);

            var role = await _roleRepository.Query().FirstOrDefaultAsync(x => x.Id == form.Id);
            if(role != null)
            {
                //編輯角色權限
                var olds =  await _privilegeRepository.Query().Where(x => x.RoleId == form.Id).ToListAsync();
                if(olds.Count > 0)
                {
                    beforeData["FunctionId"] = string.Join(", ", olds.Select(x => x.FunctionId));
                   await _service.DeletePrivilegesAsync(olds);
                }
                if(form.PrivilegeList.Count > 0)
                {
                    List<Privilege> adds = new List<Privilege>();
                    form.PrivilegeList.ForEach(privilege => {
                        if (privilege.IsVisble)
                        {
                            adds.Add(new Privilege { FunctionId = privilege.FuncitonId, RoleId = form.Id });
                        }
                    });

                    afterData["FunctionId"] = string.Join(", ", form.PrivilegeList.Where(x => x.IsVisble).Select(x => x.FuncitonId).ToList());
                    await _service.AddPrivilegesAsync(adds);
                }
                //編輯角色權限明細
                var oldDetails = await _privilegeDetailRepository.Query().Where(x => x.RoleId == form.Id).ToListAsync();
                if (oldDetails.Count > 0)
                {
                    beforeData["FunctionDetailId"] = string.Join(", ", oldDetails.Select(x => x.FunctionDetailId));
                    await _service.DeletePrivilegeDetailAsync(oldDetails);
                }
                if (form.PrivilegeDetailList.Count > 0)
                {
                    List<PrivilegeDetail> adds = new List<PrivilegeDetail>();
                    form.PrivilegeDetailList.ForEach(privilegeDetail => {
                        if (privilegeDetail.IsVisble)
                        {
                            adds.Add(new PrivilegeDetail { FunctionDetailId = privilegeDetail.FuncitonDetailId, RoleId = form.Id });
                        }
                    });
                    afterData["FunctionDetailId"] = string.Join(", ", form.PrivilegeDetailList.Where(x => x.IsVisble).Select(x => x.FuncitonDetailId).ToList());
                    await _service.AddPrivilegeDetailAsync(adds);
                }

                //系統操作紀錄
                SystemOperationLog sol = new SystemOperationLog
                {
                    SystemType = 2,
                    UserId = currentUser.Id,
                    OperationType = OperationType.MODIFY,
                    FunctionId = FunctionConstants.ROLES,
                    OperationTable = DataBaseConstants.CORE_PRIVILEGE + ", " + DataBaseConstants.CORE_PRIVILEGEDETAIL,
                    OperationData = JsonConvert.SerializeObject(operationData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationDataCount = 1,
                    OperationBeforeContent = JsonConvert.SerializeObject(beforeData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    OperationAfterContent = JsonConvert.SerializeObject(afterData, Formatting.None, new JsonSerializerSettings() { ReferenceLoopHandling = ReferenceLoopHandling.Ignore }),
                    UserIp = userIp,
                    OperationTime = now
                };

                //儲存
                _apiLogServiceRepository.AddOperationLog(sol);
            }

            Dictionary<string, object> res = new Dictionary<string, object>();
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }

        [HttpPost("queryPrivilegeDetail/{id}")]
        public async Task<IActionResult> QueryPrivilegeDetail(long id)
        {
            var success = true;
            var message = "";
            Dictionary<string, object> res = new Dictionary<string, object>();
            var privilegeDetail = await _privilegeDetailRepository.Query().Include(x => x.FunctionDetail).Where(x => x.RoleId == id).ToArrayAsync();
            var functionDetailList = await _functionDetailRepository.Query().ToArrayAsync();

            var list = new List<PrivilegeDetailData>();
            if (privilegeDetail == null || privilegeDetail.Count() == 0)
            {
                foreach (var fun in functionDetailList)
                {
                    list.Add(new PrivilegeDetailData
                    {
                        FuncitonDetailId = fun.Id,
                        FunctionId = fun.FunctionId,
                        FunctionDetailDescription = fun.FunctionDetailDescription
                    });
                }
                success = true;
                message = "角色查無權限";
                
            }
            else
            {
                foreach (var fun in functionDetailList)
                {
                    bool isVisble = false;
                    foreach (var privilege in privilegeDetail)
                    {
                        if (privilege.FunctionDetailId == fun.Id)
                        {
                            isVisble = true;
                            break;
                        }
                    }
                    list.Add(new PrivilegeDetailData
                    {
                        FuncitonDetailId = fun.Id,
                        FunctionId = fun.FunctionId,
                        FunctionDetailDescription = fun.FunctionDetailDescription,
                        IsVisble = isVisble
                    });
                }

                success = true;
                message = "查權限明細成功";
                //res.Add("data", privilegeDetail);
            }

            res.Add("list", list);
            res.Add("success",success);
            res.Add("message", message);

            return Json(res);
        }

        [HttpGet("queryAllFunction")]

        public IActionResult queryAllFunction()
        {
            try
            {
                var success = true;
                var message = "";
                Dictionary<string, object> res = new Dictionary<string, object>();
                var result = _funRepository.Query().ToArray();
                if (result.Count() > 0)
                {
                    Dictionary<long, string> dic = new Dictionary<long, string>();
                    foreach (var item in result)
                    {
                        dic.Add(item.Id, item.FunctionName);
                    }
                    success = true;
                    message = "查詢成功";
                    res.Add("data", dic);
                }
                else
                {
                    success = true;
                    message = "查無資料";
                }
                res.Add("success", success);
                res.Add("message", message);
                return Json(res);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }

        }

        //[HttpGet("queryPrivilegeDetail")]

        //public async Task<IActionResult> queryPrivilegeDetail()
        //{
        //    var success = true;
        //    var message = "";
        //    Dictionary<string, object> res = new Dictionary<string, object>();
        //    var result = await _privilegeDetailRepository.Query().ToArrayAsync();
        //    if (result.Count() > 0)
        //    {
        //        success = true;
        //        message = "查詢成功";
        //        res.Add("data", result);
        //    }
        //    else
        //    {
        //        success = true;
        //        message = "查無資料";
        //    }
        //    res.Add("success", success);
        //    res.Add("message", message);
        //    return Json(res);
        //}

        [HttpGet("queryUserPrivilegeDetail")]

        public IActionResult queryUserPrivilegeDetail()
        {
            var success = false;
            var message = "";
            Dictionary<string, object> res = new Dictionary<string, object>();
            var user = _workContext.GetCurrentUser();
            var userDetail = _userRepository.Query().Include(x => x.Roles).Where(x => x.Id == user.Result.Id).FirstOrDefault();
            if (userDetail != null)
            {
                long roleId = userDetail.Roles[0].RoleId;
                if (roleId != 0)
                {
                    var userPrivilegeDetail = _privilegeDetailRepository.Query().Where(x => x.RoleId == roleId).ToArray();
                    if(userPrivilegeDetail != null)
                    {
                        success = true;
                        message = "查詢登入使用者的權限明細成功";
                        res.Add("data", userPrivilegeDetail);
                    }
                    else
                    {
                        success = true;
                        message = "查詢登入使用者無權限明細";
                    }
                }
                else
                {
                    success = false;
                    message = "查詢無目前登入者角色";
                }
            }
            else
            {
                success = false;
                message = "查詢無目前登入者明細";
            }
            res.Add("success",success);
            res.Add("message", message);
            return Json(res);
        }

        [HttpGet("queryUserPrivilege")]

        public IActionResult queryUserPrivilege()
        {
            var success = false;
            var message = "";
            Dictionary<string, object> res = new Dictionary<string, object>();
            var user = _workContext.GetCurrentUser();
            var userDetail = _userRepository.Query().Include(x => x.Roles).Where(x => x.Id == user.Result.Id).FirstOrDefault();
            if (userDetail != null)
            {
                long roleId = userDetail.Roles[0].RoleId;
                if (roleId != 0)
                {
                    var userPrivilegeDetail = _privilegeRepository.Query().Where(x => x.RoleId == roleId).ToArray();
                    if (userPrivilegeDetail != null)
                    {
                        success = true;
                        message = "查詢登入使用者的權限明細成功";
                        res.Add("data", userPrivilegeDetail);
                    }
                    else
                    {
                        success = true;
                        message = "查詢登入使用者無權限明細";
                    }
                }
                else
                {
                    success = false;
                    message = "查詢無目前登入者角色";
                }
            }
            else
            {
                success = false;
                message = "查詢無目前登入者明細";
            }
            res.Add("success", success);
            res.Add("message", message);
            return Json(res);
        }

    }
}
