// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGItemOfflineRestorePacket : IMessage<DGItemOfflineRestorePacket>
    {
        private static readonly MessageParser<DGItemOfflineRestorePacket> _parser = new MessageParser<DGItemOfflineRestorePacket>(() => new DGItemOfflineRestorePacket());
        
        public static MessageParser<DGItemOfflineRestorePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGItemOfflineRestorePacket() { OnConstruction(); }

        partial void OnConstruction();

        private readonly Google.Protobuf.Collections.RepeatedField<TItemData> items_ = new Google.Protobuf.Collections.RepeatedField<TItemData>();
        public Google.Protobuf.Collections.RepeatedField<TItemData> Items { get { return items_; } }

        public DGItemOfflineRestorePacket Clone() { return new DGItemOfflineRestorePacket(this); }

        public DGItemOfflineRestorePacket(DGItemOfflineRestorePacket other) : this()
        {
            items_.Add(other.items_);
        }

        public override bool Equals(object other) { return Equals(other as DGItemOfflineRestorePacket); }
        
        public bool Equals(DGItemOfflineRestorePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGItemOfflineRestorePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
