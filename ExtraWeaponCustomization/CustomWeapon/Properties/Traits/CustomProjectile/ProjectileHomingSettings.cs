using EWC.Utils.Extensions;
using System;
using System.Text.Json;

namespace EWC.CustomWeapon.Properties.Traits.CustomProjectile
{
    public sealed class ProjectileHomingSettings
    {
        public bool UseSteadyStrength { get; private set; } = false;

        public float InitialHomingStrength { get; private set; } = 0f;
        public float InitialHomingDuration { get; private set; } = 0f;

        public float HomingStrength { get; private set; } = 0f;
        public float HomingDelay { get; private set; } = 0f;
        public float HomingMaxDist { get; private set; } = 50f;
        public float HomingMinDist { get; private set; } = 15f;
        public float HomingDistExponent { get; private set; } = 2f;

        public TargetingMode TargetMode { get; private set; } = TargetingMode.Normal;
        public TargetingPriority TargetPriority { get; private set; } = TargetingPriority.Angle;

        public float SearchAngle { get; private set; } = 0f;
        public float SearchRange { get; private set; } = 50f;
        public float SearchCooldown { get; private set; } = 0.1f;
        public SearchMode SearchInitialMode { get; private set; } = SearchMode.Normal;
        public StopSearchMode SearchStopMode { get; private set; } = StopSearchMode.None;
        public bool SearchStayOnTarget { get; private set; } = false;
        public bool SearchIgnoreWalls { get; private set;} = false;
        public bool SearchIgnoreInvisibility { get; private set; } = false;
        public bool SearchTagOnly { get; private set; } = false;

        public bool HomingEnabled => HomingStrength > 0f || InitialHomingStrength > 0f;

        public void Serialize(Utf8JsonWriter writer)
        {
            writer.WriteStartObject();
            writer.WriteBoolean(nameof(UseSteadyStrength), UseSteadyStrength);
            writer.WriteNumber(nameof(InitialHomingStrength), InitialHomingStrength);
            writer.WriteNumber(nameof(InitialHomingDuration), InitialHomingDuration);
            writer.WriteNumber(nameof(HomingStrength), HomingStrength);
            writer.WriteNumber(nameof(HomingDelay), HomingDelay);
            writer.WriteNumber(nameof(HomingMaxDist), HomingMaxDist);
            writer.WriteNumber(nameof(HomingMinDist), HomingMinDist);
            writer.WriteNumber(nameof(HomingDistExponent), HomingDistExponent);
            writer.WriteString(nameof(TargetMode), TargetMode.ToString());
            writer.WriteString(nameof(TargetPriority), TargetPriority.ToString());
            writer.WriteNumber(nameof(SearchAngle), SearchAngle);
            writer.WriteNumber(nameof(SearchRange), SearchRange);
            writer.WriteNumber(nameof(SearchCooldown), SearchCooldown);
            writer.WriteString(nameof(SearchInitialMode), SearchInitialMode.ToString());
            writer.WriteString(nameof(SearchStopMode), SearchStopMode.ToString());
            writer.WriteBoolean(nameof(SearchStayOnTarget), SearchStayOnTarget);
            writer.WriteBoolean(nameof(SearchIgnoreWalls), SearchIgnoreWalls);
            writer.WriteBoolean(nameof(SearchIgnoreInvisibility), SearchIgnoreInvisibility);
            writer.WriteBoolean(nameof(SearchTagOnly), SearchTagOnly);
            writer.WriteEndObject();
        }

        private bool DeserializeProperty(string propertyName, ref Utf8JsonReader reader)
        {
            switch (propertyName)
            {
                case "usesteadystrength":
                case "steadystrength":
                    UseSteadyStrength = reader.GetBoolean();
                    break;

                case "initialhomingstrength":
                case "initialstrength":
                    InitialHomingStrength = reader.GetSingle();
                    break;
                case "initialhomingduration":
                case "initialduration":
                    InitialHomingDuration = reader.GetSingle();
                    break;

                case "homingstrength":
                case "strength":
                    HomingStrength = reader.GetSingle();
                    break;
                case "homingdelay":
                case "delay":
                    HomingDelay = reader.GetSingle();
                    break;
                case "homingmaxdist":
                case "maxdist":
                    HomingMaxDist = reader.GetSingle();
                    break;
                case "homingmindist":
                case "mindist":
                    HomingMinDist = reader.GetSingle();
                    break;
                case "homingdistexponent":
                case "distexponent":
                    HomingDistExponent = reader.GetSingle();
                    break;

                case "targetingmode":
                case "targetmode":
                    TargetMode = reader.GetString()!.ToEnum(TargetingMode.Normal);
                    break;
                case "targetingpriority":
                case "targetpriority":
                    TargetPriority = reader.GetString()!.ToEnum(TargetingPriority.Angle);
                    break;

                case "searchangle":
                case "angle":
                    SearchAngle = reader.GetSingle();
                    break;
                case "searchrange":
                case "range":
                    SearchRange = reader.GetSingle();
                    break;
                case "searchcooldown":
                case "cooldown":
                    SearchCooldown = reader.GetSingle();
                    break;
                case "searchinitialmode":
                case "initialmode":
                    SearchInitialMode = reader.GetString()!.ToEnum(SearchMode.Normal);
                    break;
                case "searchstopmode":
                case "stopmode":
                    SearchStopMode = ToStopSearchMode(reader.GetString()!);
                    break;
                case "searchstayontarget":
                case "stayontarget":
                    SearchStayOnTarget = reader.GetBoolean();
                    break;
                case "searchignorewalls":
                case "ignorewalls":
                    SearchIgnoreWalls = reader.GetBoolean();
                    break;
                case "searchignoreinvisibility":
                case "searchignoreinvis":
                case "ignoreinvisibility":
                case "ignoreinvis":
                    SearchIgnoreInvisibility = reader.GetBoolean();
                    break;
                case "searchtagonly":
                case "tagonly":
                    SearchTagOnly = reader.GetBoolean();
                    break;
                default:
                    return false;
            }
            return true;
        }

        public void Deserialize(ref Utf8JsonReader reader)
        {
            if (reader.TokenType != JsonTokenType.StartObject) throw new Exception("Expected StartObject token");

            while (reader.Read())
            {
                if (reader.TokenType == JsonTokenType.EndObject) return;

                if (reader.TokenType != JsonTokenType.PropertyName) throw new JsonException("Expected PropertyName token");

                string property = reader.GetString()!;
                reader.Read();
                if (!DeserializeProperty(property.ToLowerInvariant().Replace(" ", ""), ref reader))
                    EWCLogger.Warning($"Property name \"{property}\" does not exist on Projectile.HomingSettings");
            }

            throw new JsonException("Expected EndObject token");
        }

        private static StopSearchMode ToStopSearchMode(string value)
        {
            value = value.Replace(" ", null).ToLowerInvariant();
            StopSearchMode result = StopSearchMode.None;
            if (value.Contains("pierce"))
                result |= StopSearchMode.Pierce;
            if (value.Contains("dead"))
                result |= StopSearchMode.Dead;
            if (value.Contains("invalid") || value.Contains("novalid"))
                result |= StopSearchMode.Invalid;
            return result;
        }
    }

    public enum SearchMode
    {
        None,
        Normal,
        AimDir, AimDirection = AimDir,
        AutoAim
    }

    [Flags]
    public enum StopSearchMode
    {
        None = 0,
        Pierce = 1,
        Dead = 2,
        Invalid = 4, NoValid = Invalid
    }
}
