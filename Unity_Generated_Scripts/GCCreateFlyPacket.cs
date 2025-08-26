// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCCreateFlyPacket : IMessage<GCCreateFlyPacket>
    {
        private static readonly MessageParser<GCCreateFlyPacket> _parser = new MessageParser<GCCreateFlyPacket>(() => new GCCreateFlyPacket());
        
        public static MessageParser<GCCreateFlyPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCCreateFlyPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint type_;
        public uint Type
        {
            get { return type_; }
            set { type_ = value; }
        }

        private uint start_vid_;
        public uint StartVid
        {
            get { return start_vid_; }
            set { start_vid_ = value; }
        }

        private uint end_vid_;
        public uint EndVid
        {
            get { return end_vid_; }
            set { end_vid_ = value; }
        }

        public GCCreateFlyPacket Clone() { return new GCCreateFlyPacket(this); }

        public GCCreateFlyPacket(GCCreateFlyPacket other) : this()
        {
            type_ = other.type_;
            start_vid_ = other.start_vid_;
            end_vid_ = other.end_vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCCreateFlyPacket); }
        
        public bool Equals(GCCreateFlyPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCCreateFlyPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
