// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

using System.Linq;
using System.Threading.Tasks;
using Microting.eFormTrashInspectionBase.Infrastructure.Data;
using Microting.eFormTrashInspectionBase.Infrastructure.Data.Entities;
using Rebus.Handlers;
using ServiceTrashInspectionPlugin.Infrastructure.Helpers;
using ServiceTrashInspectionPlugin.Messages;

namespace ServiceTrashInspectionPlugin.Handlers;

public class EformParsingErrorHandler : IHandleMessages<EformParsingError>
{
    private readonly TrashInspectionPnDbContext _dbContext;

    public EformParsingErrorHandler(DbContextHelper dbContextHelper)
    {
        _dbContext = dbContextHelper.GetDbContext();
    }

#pragma warning disable 1998
    public async Task Handle(EformParsingError message)
    {
        TrashInspectionCase trashInspectionCase =
            _dbContext.TrashInspectionCases.SingleOrDefault(x => x.SdkCaseId == message.CaseId.ToString());
        if (trashInspectionCase != null)
        {
            if (trashInspectionCase.Status < 110)
            {
                trashInspectionCase.Status = 110;
                await trashInspectionCase.Update(_dbContext);
            }
        }
    }
}