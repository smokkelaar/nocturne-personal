Therapy settings and the preferences of the user and the tenant.

```resources Profiles
```

## Good to know

- A profile is a named set of therapy settings and four schedules by time of day: basal rate, carb ratio, sensitivity and target range. Each part is its own record.
- A legacy Nightscout profile is stored as these separate parts. The Nightscout API reference shows the mapping.
- After upgrading an existing database to Personal 0.4.5, review `carbs_hr` for each tenant. Older uploads that omitted it may still show the old stored default of 20 g/hour. Re-upload those profiles without `carbs_hr`, or set the intended rate. An explicit 20 g/hour is valid and must be retained.
