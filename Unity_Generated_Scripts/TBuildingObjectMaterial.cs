// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class TBuildingObjectMaterial : IMessage<TBuildingObjectMaterial>
    {
        private static readonly MessageParser<TBuildingObjectMaterial> _parser = new MessageParser<TBuildingObjectMaterial>(() => new TBuildingObjectMaterial());
        
        public static MessageParser<TBuildingObjectMaterial> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public TBuildingObjectMaterial() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_vnum_;
        public uint ItemVnum
        {
            get { return item_vnum_; }
            set { item_vnum_ = value; }
        }

        private uint count_;
        public uint Count
        {
            get { return count_; }
            set { count_ = value; }
        }

        public TBuildingObjectMaterial Clone() { return new TBuildingObjectMaterial(this); }

        public TBuildingObjectMaterial(TBuildingObjectMaterial other) : this()
        {
            item_vnum_ = other.item_vnum_;
            count_ = other.count_;
        }

        public override bool Equals(object other) { return Equals(other as TBuildingObjectMaterial); }
        
        public bool Equals(TBuildingObjectMaterial other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(TBuildingObjectMaterial other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
