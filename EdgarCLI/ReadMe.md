/ticker/facts/dei|usgaap|other key under facts/factName/units/USD or EUR or YEN or whatever keys under the unit key/

So then,
/ticker/facts
should show the links for each key under facts, recursive

/ticker/facts/


routes to the api should be like

/AAPL/revenue/
	and the data layer must map revenue 
	to where revenues live in the datasource

that brings us to the datasource and the datasource is a system
of 
- cache ticker to edgar cik mapping
	- backed by api endpoint
	- has write through
	- loads from write through
	- supports querying
- cache edgar facts object
	- backed by api endpoint
	- has write through
	- loads from write through
	- supports querying

So then /AAPL/revenue endpoint looks like
	
	fundamentalsService.GetAnnualRevenue(AAPL) ->
		var revenues = fundamentalsData.GetAnnualRevenue(AAPL) ->
			var filerMeta = tickerToCikQueryableCache.Get(AAPL) ->
							if not dict.TryGet(AAPL, out FilerMeta meta)
								meta = backing.Get(AAPL) //backing will may itself be dependent on queryable cache
								dict[AAPL] = meta
							return meta
			var factsNodeName = options.EdgarFactsNodeName; //likely always "facts"
			var itemsNodeName = options.EdgarFactsUnitsNodeName;//likely always "units"
			var itemsFormNodeName = options.EdgarFacts.EdgarFactsUnitsFormNodeName;//likely always "form"
			var tenKFormName = 	options.EdgarFactsUnitsForm10K;//likely always "10-K" 
			var annualRevenues = 
			filterMeta
			.RevenueTags
			.TakeWhile((revnueTag)=>fundamentalsQueryableCache.Query(AAPL,
			{
				Path=[factsNodeName,filterMeta.AccountingStandard,revenueTag,itemsNodeName],
				Filter=[{Key=tenKFormName, Operator=eq, Value=tenKFormName }],
				Projection = [] //take the whole object dont project
			}) is null)
			.Select((tenKRev=>new TimeSeriesDataPoint(tenKRev.Year, tenKRev.value); //second parameter is a path, filter, and projection. it will find the object at key, then find object at path, then filter, then project

			return annualRevenues;
		return revenues;

Another way might be 

		GET /datasets/edgar -> [annualrevenue,quarerlyrevenue,netincome...]

returns meta about the data sets like below

		{
			name:annualrevenue
			type:timeseries,
			parameters:[ticker]
		}

And to get records we do:

		POST /datasets/edgar/annualrevenue/records
		payload: { } //json that the dataset annual revenue expects

So then the server side becomes:
		
		datasets[edgar][annualrevenue].GetRecords(payload) ->
			
			var dataPointsPaths = this.edgarFacts.GetPaths(payload.Ticker, this.dataSetOptions.FactName)

			var dataPoints = dataPointsPaths
			.TakeWhile(p=> edgarFactsQueryableCache.Query(payload.Ticker, p, payload.Filter, payload.Projection) is null)

								

		return dataPoints

