// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCObserverAddPacket : IMessage<GCObserverAddPacket>
    {
        private static readonly MessageParser<GCObserverAddPacket> _parser = new MessageParser<GCObserverAddPacket>(() => new GCObserverAddPacket());
        
        public static MessageParser<GCObserverAddPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCObserverAddPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private int x_;
        public int X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private int y_;
        public int Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        public GCObserverAddPacket Clone() { return new GCObserverAddPacket(this); }

        public GCObserverAddPacket(GCObserverAddPacket other) : this()
        {
            vid_ = other.vid_;
            x_ = other.x_;
            y_ = other.y_;
        }

        public override bool Equals(object other) { return Equals(other as GCObserverAddPacket); }
        
        public bool Equals(GCObserverAddPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCObserverAddPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
