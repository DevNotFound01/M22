// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCObserverRemovePacket : IMessage<GCObserverRemovePacket>
    {
        private static readonly MessageParser<GCObserverRemovePacket> _parser = new MessageParser<GCObserverRemovePacket>(() => new GCObserverRemovePacket());
        
        public static MessageParser<GCObserverRemovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCObserverRemovePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        public GCObserverRemovePacket Clone() { return new GCObserverRemovePacket(this); }

        public GCObserverRemovePacket(GCObserverRemovePacket other) : this()
        {
            vid_ = other.vid_;
        }

        public override bool Equals(object other) { return Equals(other as GCObserverRemovePacket); }
        
        public bool Equals(GCObserverRemovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCObserverRemovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
