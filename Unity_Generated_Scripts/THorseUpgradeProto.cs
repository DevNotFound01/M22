// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class THorseUpgradeProto : IMessage<THorseUpgradeProto>
    {
        private static readonly MessageParser<THorseUpgradeProto> _parser = new MessageParser<THorseUpgradeProto>(() => new THorseUpgradeProto());
        
        public static MessageParser<THorseUpgradeProto> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public THorseUpgradeProto() { OnConstruction(); }

        partial void OnConstruction();

        private uint upgrade_type_;
        public uint UpgradeType
        {
            get { return upgrade_type_; }
            set { upgrade_type_ = value; }
        }

        private uint level_;
        public uint Level
        {
            get { return level_; }
            set { level_ = value; }
        }

        private uint level_limit_;
        public uint LevelLimit
        {
            get { return level_limit_; }
            set { level_limit_ = value; }
        }

        private uint refine_id_;
        public uint RefineId
        {
            get { return refine_id_; }
            set { refine_id_ = value; }
        }

        public THorseUpgradeProto Clone() { return new THorseUpgradeProto(this); }

        public THorseUpgradeProto(THorseUpgradeProto other) : this()
        {
            upgrade_type_ = other.upgrade_type_;
            level_ = other.level_;
            level_limit_ = other.level_limit_;
            refine_id_ = other.refine_id_;
        }

        public override bool Equals(object other) { return Equals(other as THorseUpgradeProto); }
        
        public bool Equals(THorseUpgradeProto other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(THorseUpgradeProto other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
