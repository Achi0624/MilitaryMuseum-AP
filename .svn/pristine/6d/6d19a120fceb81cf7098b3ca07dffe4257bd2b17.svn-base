using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using NPOI.SS.UserModel;
using SimplCommerce.Infrastructure;
using SimplCommerce.Module.Core.Models;
using SimplCommerce.Module.Member.Areas.Member.ViewModels;
using SimplCommerce.Module.Member.Models;

namespace SimplCommerce.Module.Member.Services
{
    public interface IImportMemberService
    {
        UserImport GetUserImport(long userImportId);

        Task<Result<Dictionary<string, long>>> ImportExcelAsync(IFormFile file);

        IWorkbook GetImportExcelResult(long userImportId);

        Task<Result<Dictionary<string, long>>> ImportEditExcelAsync(IFormFile file);

        IWorkbook GetImportEditExcelResult(long userImportId);

        Task<Result<Dictionary<string, long>>> ImportChangeExcelAsync(IFormFile file);

        IWorkbook GetImportChangeExcelResult(long userImportId);

        Task<Result<Dictionary<string, long>>> ImportVIPExcelAsync(IFormFile file);

        IWorkbook GetImportVIPExcelResult(long userImportId);

        Task<Result<Dictionary<string, long>>> ImportSpecialExcelAsync(IFormFile file);

        IWorkbook GetImportSpecialExcelResult(long userImportId);

        //IWorkbook GetExportWeekendReport();

        IWorkbook GetExportWeekendReportNew(WeekendReport request);
        IWorkbook GetExportWeekendReportNewVersion(WeekendReport request);

    }
}
