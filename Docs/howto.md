<!-- TOC -->
* [Authentication](#authentication)
* [The Audit Data](#the-audit-data)
  * [Structure of the audit data](#structure-of-the-audit-data)
    * [Field descriptions](#field-descriptions)
  * [Sending single audit entries](#sending-single-audit-entries)
  * [Sending bulk audit entries](#sending-bulk-audit-entries)
  * [Return data](#return-data)
    * [Single endpoint](#single-endpoint)
    * [Bulk endpoint](#bulk-endpoint)
* [Advanced topics](#advanced-topics)
  * [Request tracing](#request-tracing)
<!-- TOC -->

# Authentication
Authentication is done via an Apikey. 
This Apikey can be requested by contacting the team at team@example.is.

The Apikey is sent as a part of the `Authorization` header and uses  the `ApiKey` prefix.

Example:

```http request
> POST /api/audit/create HTTP/1.1
> Content-Type: application/json
> Authorization: ApiKey YOUR_API_KEY
```
> [!IMPORTANT]  
> The authorization header must be set for all requests made to endpoints under the `/api/audit` path.

# The Audit Data
There are two ways to send audit information to the system. Via single audit entries or bulk insert. 
The **single endpoint** is tailored for low traffic systems that have occasional lookups and want to record the audit data as it happens in the system.
The **bulk endpoint** is intended for high-traffic systems or systems that prefer to send their audit information as a large end-of-day operation rather than 
piecemeal through the day.

## Structure of the audit data
The reference documentation for the system can be found at `api-reference/index.html`

Example of a complete audit entry (all fields)
```json
{
	"accessTimestamp": "2024-09-19T14:42:10",
	"action": {
		"description": "Uppfletting vegna vitjunar",
		"type": "view"
	},
	"affects": {
		"fullname": "Jón Jónsson",
		"nationalId": "xxXXxxYYYY"
	},
	"onBehalfOf": {
		"loginid": "DOMAIN\\user",
		"type": "manual",
		"EmployeeId": "564897",
		"NationalId": "0101302989",
		"FullName": "Jón Jónsson"
	},
	"reasons": [{
		"description": "heilsugaeslu heimsokn",
		"Language": "is"
		},{
		"description": "GP visit",
		"Language": "en"
		}],
	"relations": [{
		"description": "Sögukerfi HHS",
		"systemid": "saga-1.5.64",
		"systemname": "saga",
		"externalId": ""
		}],
	"results": {
		"result": "Granted",
		"reason": ""
	},
	"terminal": {
		"department": "Heimilislaekningar",
		"location": "Urdarhvarf",
		"deviceid": "LS-50056-KLJ",
		"unit": "Deild2"
	},
	"treatment": {
		"linktype": "Link",
		"description": "Heimilislaeknir"
	},
	"furtherdetails": {
		"internalChangeId": "da518124e10e4e528d18b89bd7e391dc"
	},
	"privacy": {
		"scope": "Sensitive",
		"fields": "truflokkur, kynhneigd"
  	}
}
```

### Field descriptions

| Field                           | Type   | Required | Description                                                                                                                                                                                                                                                                                                                                              |
|---------------------------------|--------|----------|----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| accessTimestamp                 | string | Y        | The timestamp that the data was accessed by the requesting system.                                                                                                                                                                                                                                                                                       |
| action.type                     | string | Y        | The type of action taken upon the patient data., one of Lookup, View, Change, Deletion, Sharing, Registration, Printing, Other                                                                                                                                                                                                                           |
| action.description              | string | N        | If Type is of type Other then the description field must contain a description of the action.                                                                                                                                                                                                                                                            |
| affects.fullName                | string | Y        | The full name of the person/patient                                                                                                                                                                                                                                                                                                                      |
| affects.nationalId              | string | Y        | The national id of the person/patient that the information belongs to                                                                                                                                                                                                                                                                                    |
| onbehalfof.loginid              | string | Y        | Unique login id of the user or the system credentials of the automated process.                                                                                                                                                                                                                                                                          |
| onbehalfof.employeeId           | string | N        | The unique employee identifier                                                                                                                                                                                                                                                                                                                           |
| onbehalfof.fullName             | string | N        | The full name of the person that initiated or completed the operation that processed the data In case of automation then this should contain the name of the event that triggered the operation or the name of the trigger                                                                                                                               |
| onbehalfof.nationalId           | string | N        | The national id of the person that requested the operation.                                                                                                                                                                                                                                                                                              |
| onbehalfof.type                 | string | N        | Category of the type of process initiated the request. One of Manual, Automation, Schedule                                                                                                                                                                                                                                                               |
| reasons.description             | string | Y        | A plain text description of the reason why the data was requested by the requester system.                                                                                                                                                                                                                                                               |
| reasons.language                | string | Y        | The language of the description text, one of IS, EN, PL                                                                                                                                                                                                                                                                                                  |
| results.result                  | string | Y        | Describes the result of the data request operation, one of Granted, Denied, Pending                                                                                                                                                                                                                                                                      |
| results.reason                  | string | N        | Optional, the reason why an operation was NOT granted.                                                                                                                                                                                                                                                                                                   |
| terminal.department             | string | Y        | The name or identifier of the department that this terminal belongs to.                                                                                                                                                                                                                                                                                  |
| terminal.deviceid               | string | Y        | Unique identifier or name of the computer terminal or device running the software. For mobile operating devices, such as ambulances, use the IMEI number of the mobile device. For automatic or scheduled jobs, use the name of the automatic job as it is stored in the software system, ex. hsu\database_proc, "scheduled_nightly_job_clean_db" etc... |
| terminal.location               | string | Y        | The name of the company or place of business that owns or operates this terminal. For mobile units, such as ambulances, the operator should be used here, ex. “Slökkvilið höfuðborgarsvæðissins” or “HSU” etc...                                                                                                                                         |
| terminal.unit                   | string | N        | If applicable, the department unit that this terminal belongs to. For mobile operating units such as ambulances the call sign of the ambulance can be used, such as "501". For automatic or scheduled jobs that are not operated by a human then the name of the computer system or the name of the database should be used here                         |
| treatment.linktype              | string | Y        | Describes the type of the treatment connection between the requester and the patient                                                                                                                                                                                                                                                                     |
| treatment.description           | string | N        | Description of the treatment connection.                                                                                                                                                                                                                                                                                                                 |
| furtherdetails.internalchangeid | string | N        | Internal Id for a detailed change audit in the source system. This information should be used to be able to refer directly to a detailed change audit if applicable.                                                                                                                                                                                     |
| privacy.scope                   | string | N        | Documents if the data requested included sensitive personal information as defined by the Icelandic Data Protection Authority and Act no. 90/2018 on Data Protection and the Processing of Personal Data. The type of personal information included in the data, one of None, General, Sensitive                                                         |
| privacy.fields                  | string | N        | The names of the fields that contained sensitive personal information only. This should only be the names of the fields as they appear in the system or database and under no circumstances should this contain the data itself.                                                                                                                         |
| relations.description           | string | Y        | Describes, in plain language, the relationship that this external data has to the audit entry.                                                                                                                                                                                                                                                           |
| relations.systemId              | string | Y        | The identifier of the system at the requester, something that holds meaning to the system administrators within the organization or uniquely identifies this system within the organization.                                                                                                                                                             |
| relations.systemName            | string | Y        | Name of the external system in plain language that is accessible and can be understood by the general public.                                                                                                                                                                                                                                            |
| relations.externalId            | string | N        | Unique id for an entry in the external system. This identifier is only relevant to the external system and can be used to uniquely connect the audit entry to the relevant data in the external system.                                                                                                                                                  |


## Sending single audit entries
Single audit entries are sent to the `POST /api/audit/create` endpoint.

Example
```json
{
	"accessTimestamp": "2024-09-19T14:42:10",
	"action": {
		"description": "Uppfletting vegna vitjunar",
		"type": "view"
	},
	"affects": {
		"fullname": "Jón Jónsson",
		"nationalId": "xxXXxxYYYY"
	},
	"onBehalfOf": {
		"loginid": "DOMAIN\\user",
		"type": "manual",
		"EmployeeId": "564897",
		"NationalId": "0101302989",
		"FullName": "Jón Jónsson"
	},
	"reasons": [
		{
		  "description": "heilsugaeslu heimsokn",
		  "Language": "is"
		},
		{
		  "description": "GP visit",
		  "Language": "en"
		}
	],
	"relations": [
		{
		  "description": "Sögukerfi HHS",
		  "systemid": "saga-1.5.64",
		  "systemname": "saga"
		}
	],
	"results": {
		"result": "Granted"
	},
	"terminal": {
		"department": "Heimilislaekningar",
		"location": "Urdarhvarf",
		"deviceid": "LS-50056-KLJ"
	},
	"treatment": {
		"linktype": "Link",
		"description": "Heimilislaeknir"
	}
}
```



## Sending bulk audit entries
Multiple audit entries can be sent to the `POST /api/audit/bulk` endpoint.
Each audit entry is identical in structure to what is sent into the single endpoint, the entries are sent in a `entries` array.

Example

```json
{
  "entries": [
  {
    "accessTimestamp": "2024-09-19T14:42:10",
    "action": {
      "description": "Heimsókn á heilsugæslu",
      "type": "view"
    },
    "affects": {
      "fullname": "Kappi Hvolpason",
      "nationalId": "xxXXxxYYYY"
    },
    ..snip..
  },
  {
    "accessTimestamp": "2024-09-19T14:56:00",
    "action": {
      "description": "Lyfjaendurnýjun í Heilsu",
      "type": "view"
    },
    "affects": {
      "fullname": "Dóra Könnuður",
      "nationalId": "xxXXxxYYYY"
    },
    ..snip..
  }]
}
```

## Return data

After successfully recording the audit data the service returns unique identifiers for the audit entries that were created. The calling systems
can store this information for cross referencing or to augment their own more detailed auditing entries with links to the Directorate's central audit information.

The unique entry id is returned in the `auditId` field. 

### Single endpoint
```json
{
	"auditId": "80941686fabb4b639de88d7869cef16f",
	"createTimestamp": "2024-11-04T15:09:30.683Z"
}
```

### Bulk endpoint
```json
{
	"entries": [
		{
			"auditId": "847f22b8786248bf8c4d1337ce109ed7",
			"createTimestamp": "2024-10-04T11:19:24.750Z"
		},
		{
			"auditId": "1e4d4e8bd8b74795b735f39e096e0480",
			"createTimestamp": "2024-10-04T11:19:24.750Z"
		}
	],
	"count": 2
}
```
The response entries are in the same order as they were sent to the system (i.e. first response auditId belongs to the first audit entry sent in the original request).

# Advanced topics

## Request tracing
The system supports external request correlation tracing via the `x-correlation-id` header. 
Calling systems can send a unique trace value (it is recommended to use a UUID) along with the request, this trace id is then carried through all the Directorate systems and is eventually returned in the response message.
This allows error traces to be correlated between multiple environments and systems all the way from the customer systems and through all of the Directorate systems as well.

Additionally, the audit system also supports the standard trace-context headers as described by https://www.w3.org/TR/trace-context/
