{{- define "project.name" -}}
project
{{- end -}}

{{- define "project.fullname" -}}
{{ .Release.Name }}-project
{{- end -}}
