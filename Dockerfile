FROM node:18 AS frontend-build
WORKDIR /app/frontend
COPY biblioteca-frontend/package*.json ./
RUN npm ci
COPY biblioteca-frontend/ ./
RUN npx ng build --configuration production

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend-build
WORKDIR /app
COPY BibliotecaPrestamos.API/ ./
RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=backend-build /app/publish ./
COPY --from=frontend-build /app/frontend/dist/biblioteca-frontend/browser ./wwwroot/
EXPOSE 10000
ENV PORT=10000
ENV ASPNETCORE_ENVIRONMENT=Production
ENTRYPOINT ["dotnet", "BibliotecaPrestamos.API.dll"]
