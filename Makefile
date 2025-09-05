api-dev:
	cd ./api && dotnet watch run

client-dev:
	cd ./client && npm run dev

dev:
	make -j 2 api-dev client-dev