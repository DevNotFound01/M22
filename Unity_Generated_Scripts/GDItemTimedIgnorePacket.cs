// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDItemTimedIgnorePacket : IMessage<GDItemTimedIgnorePacket>
    {
        private static readonly MessageParser<GDItemTimedIgnorePacket> _parser = new MessageParser<GDItemTimedIgnorePacket>(() => new GDItemTimedIgnorePacket());
        
        public static MessageParser<GDItemTimedIgnorePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDItemTimedIgnorePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint item_id_;
        public uint ItemId
        {
            get { return item_id_; }
            set { item_id_ = value; }
        }

        private uint ignore_duration_;
        public uint IgnoreDuration
        {
            get { return ignore_duration_; }
            set { ignore_duration_ = value; }
        }

        public GDItemTimedIgnorePacket Clone() { return new GDItemTimedIgnorePacket(this); }

        public GDItemTimedIgnorePacket(GDItemTimedIgnorePacket other) : this()
        {
            item_id_ = other.item_id_;
            ignore_duration_ = other.ignore_duration_;
        }

        public override bool Equals(object other) { return Equals(other as GDItemTimedIgnorePacket); }
        
        public bool Equals(GDItemTimedIgnorePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDItemTimedIgnorePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
