// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCPositionPacket : IMessage<GCPositionPacket>
    {
        private static readonly MessageParser<GCPositionPacket> _parser = new MessageParser<GCPositionPacket>(() => new GCPositionPacket());
        
        public static MessageParser<GCPositionPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCPositionPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private uint position_;
        public uint Position
        {
            get { return position_; }
            set { position_ = value; }
        }

        public GCPositionPacket Clone() { return new GCPositionPacket(this); }

        public GCPositionPacket(GCPositionPacket other) : this()
        {
            vid_ = other.vid_;
            position_ = other.position_;
        }

        public override bool Equals(object other) { return Equals(other as GCPositionPacket); }
        
        public bool Equals(GCPositionPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCPositionPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
