// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TWikiInfoTable : IMessage<TWikiInfoTable>
    {
        private static readonly MessageParser<TWikiInfoTable> _parser = new MessageParser<TWikiInfoTable>(() => new TWikiInfoTable());
        
        public static MessageParser<TWikiInfoTable> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TWikiInfoTable() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TWikiRefineInfo> refine_infos_ = new Google.Protobuf.Collections.RepeatedField<TWikiRefineInfo>();
        public Google.Protobuf.Collections.RepeatedField<TWikiRefineInfo> RefineInfos { get { return refine_infos_; } }

        private readonly Google.Protobuf.Collections.RepeatedField<TWikiChestDropInfo> chest_infos_ = new Google.Protobuf.Collections.RepeatedField<TWikiChestDropInfo>();
        public Google.Protobuf.Collections.RepeatedField<TWikiChestDropInfo> ChestInfos { get { return chest_infos_; } }

        private bool is_common_;
        public bool IsCommon
        {
            get { return is_common_; }
            set { is_common_ = value; }
        }

        private uint origin_vnum_;
        public uint OriginVnum
        {
            get { return origin_vnum_; }
            set { origin_vnum_ = value; }
        }

        public TWikiInfoTable Clone() { return new TWikiInfoTable(this); }

        public TWikiInfoTable(TWikiInfoTable other) : this()
        {
            refine_infos_.Add(other.refine_infos_);
            chest_infos_.Add(other.chest_infos_);
            is_common_ = other.is_common_;
            origin_vnum_ = other.origin_vnum_;
        }

        public override bool Equals(object other) { return Equals(other as TWikiInfoTable); }
        
        public bool Equals(TWikiInfoTable other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TWikiInfoTable other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
