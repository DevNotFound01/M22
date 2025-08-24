// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCEquipmentPageLoadPacket : IMessage<GCEquipmentPageLoadPacket>
    {
        private static readonly MessageParser<GCEquipmentPageLoadPacket> _parser = new MessageParser<GCEquipmentPageLoadPacket>(() => new GCEquipmentPageLoadPacket());
        
        public static MessageParser<GCEquipmentPageLoadPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCEquipmentPageLoadPacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TEquipmentPageInfo> pages_ = new Google.Protobuf.Collections.RepeatedField<TEquipmentPageInfo>();
        public Google.Protobuf.Collections.RepeatedField<TEquipmentPageInfo> Pages { get { return pages_; } }

        private uint selected_index_;
        public uint SelectedIndex
        {
            get { return selected_index_; }
            set { selected_index_ = value; }
        }

        public GCEquipmentPageLoadPacket Clone() { return new GCEquipmentPageLoadPacket(this); }

        public GCEquipmentPageLoadPacket(GCEquipmentPageLoadPacket other) : this()
        {
            pages_.Add(other.pages_);
            selected_index_ = other.selected_index_;
        }

        public override bool Equals(object other) { return Equals(other as GCEquipmentPageLoadPacket); }
        
        public bool Equals(GCEquipmentPageLoadPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCEquipmentPageLoadPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
